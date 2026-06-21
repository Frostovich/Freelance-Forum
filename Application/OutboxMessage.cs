namespace forum.Application;

public class OutboxMessage
{
    public Guid MessageId { get; private set; } =  Guid.NewGuid();
    public string Content { get; private set; }
    public string TypeMessageEvent { get; private set; }
    public DateTime? processedAt { get; private set; }
    public DateTime OcurredAt { get; private set; }

    public void MarkedType()
    {
        processedAt = DateTime.Now;   
    }

    public OutboxMessage(Guid  messageId, string content, string Event, DateTime? processedAt, DateTime? OcurredAt)
    {
        MessageId = messageId;
        Content = content;
        TypeMessageEvent = Event;
        OcurredAt = DateTime.UtcNow;
        
    }

    public OutboxMessage()
    {
        
    }
}