namespace forum.DomainEntities.DomainExceptions;

public class PasswordException : Exception
{
    protected PasswordException(string message) : base(message)
    {
        
    }
}

public class PasswordNullException : PasswordException
{
    public PasswordNullException(string password) : base($"{password} cant be null")
    {
        
    }
}