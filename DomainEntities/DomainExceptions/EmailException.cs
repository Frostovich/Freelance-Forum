namespace forum.DomainEntities.DomainExceptions;

public class EmailException :  Exception
{
    protected EmailException(string message) : base(message)
    {
    }
}

public class EmailNullException : EmailException
{
    public EmailNullException(string emailAdress) : base($"{emailAdress} cannot be null")
    {
        
    }
}