using System.ComponentModel.DataAnnotations;
using forum.DomainEntities.Aggregate.Order;
using forum.DomainEntities.DomainExceptions;
using forum.DomainEntities.DomainHashService;


namespace forum.DomainEntities;


public class User : Entity
{
    [Required]
    public string Username { get; private set; }
    public ICollection<Topic> Topics { get; private set; }
    public ICollection<Messages>  Messages { get; private set; }
    public ICollection<Order> Orders { get; private set; }
    public Password Password { get; private set; }
    public Email Email { get; private set; }
    public DateTime CreatedAt { get; private set; }
    private  User(string username, Email email, DateTime createdAt, Password password)
    {
        if (string.IsNullOrWhiteSpace(username))
        throw new UsernameException(nameof(username));
        Email = email;
        Password = password;
        CreatedAt = createdAt;
        Username = username;
    }
    protected User(){}
}

public record Password(string UserPassword)
{
    public string Hash { get; private  set; }
    public string UserPassword { get; private set; }

    public Password Create(string CleanPassword, IHashProvider hashProvider)
    {
        if (string.IsNullOrWhiteSpace(CleanPassword) || CleanPassword.Length < 0)
            throw new PasswordNullException(CleanPassword);
        string hashedPassword = hashProvider.Secure(CleanPassword);
        return new Password(hashedPassword);
    }
    public bool Matches(string rawPassword, IHashProvider hashProvider) 
    {
        return hashProvider.Verify(rawPassword, this.Hash);
    }
    
}

public record Email(string EmailAddress)
{
    public string email { get; private set; }

    public Email Create(string emailAdress)
    {
        if (string.IsNullOrWhiteSpace(emailAdress) || emailAdress.Length < 0)
            throw new EmailNullException(emailAdress);
        return new Email(emailAdress);
    }
    
}


