using System.Text.Json.Serialization;
using forum.DomainEntities.Aggregate.Order;
using forum.DomainEntities.DomainExceptions;
using forum.DomainEntities.Aggregate.Topic;

namespace forum.DomainEntities;


public class User : AggregateRoot
{
    public string Username { get; private set; }
    public ICollection<Topic> Topics { get; private set; }
    public ICollection<Messages>  Messages { get; private set; }
    public ICollection<Order> Orders { get; private set; }
    public Password Password { get; private set; }
    public Email Email { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private User(Guid id, string username, Email email,  Password password) : base(id)
    {
        Email = email;
        Password = password;
        Username = username;
    }

    
    public static User Create(string username, Email email,  Password password)
    {
        if (string.IsNullOrWhiteSpace(username))
        {
            throw new UsernameException(nameof(username));
        }

        var id = Guid.NewGuid();
        var user = new User(id,  username, email, password);
        user.RaiseDomainEvent(new UserCreatedEvent(id, username,DateTime.UtcNow,  email, password));
        return user;
    }

    protected User(){}
}



public class Password
{
    public string UserPassword { get; init; }
    
    // Исправлено: имя параметра теперь строго совпадает с JSON ключом "userPassword"
    [JsonConstructor]
    public Password(string userPassword)
    {
        UserPassword = userPassword;
    }

    public static Password Create(string hash)
    {
        if (string.IsNullOrWhiteSpace(hash))
            throw new PasswordNullException(hash);
        
        // Здесь мы используем тот же конструктор, передавая туда хэш
        return new Password(hash);
    }

    private Password()
    {
        
    }
}


public record Email
{

    public string Value { get; init; }

    [JsonConstructor]
    public Email(string value)
    {
        Value = value;
    }

    private Email()
    {
        
    }
    public static Email Create(string emailAddress)
    {

        if (string.IsNullOrWhiteSpace(emailAddress) || !emailAddress.Contains('@'))
            throw new EmailNullException(emailAddress);

        return new Email(emailAddress);
    }
}

