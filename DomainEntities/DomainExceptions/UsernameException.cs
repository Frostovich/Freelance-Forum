namespace forum.DomainEntities.DomainExceptions;

public class UsernameException : Exception
{
    public UsernameException(string message) : base(message)
    {}
}

public class UsernameNullException : UsernameException
{
    public UsernameNullException(string username) : base($"{username} cant be null")
    {
        
    }
}