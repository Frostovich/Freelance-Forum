namespace forum.Application.Outbox.OutboxTable;

public class OutboxMessage
{
    
    public Guid MessageId { get; protected set; } 
    public string Content { get; private set; }
    public string TypeMessageEvent { get; private set; }
    public DateTime? processedAt { get; private set; } 
    public DateTime OcurredAt { get; private set; }

    
    public void MarkedType()
    {
        if (processedAt != null)
            throw new InvalidOperationException("Сообщение уже обработано!");
        processedAt = DateTime.UtcNow;   
    }

    
    private OutboxMessage() { }

    
    public OutboxMessage(string content, string typeMessageEvent)
    {
        MessageId = Guid.NewGuid(); 
        Content = content;
        TypeMessageEvent = typeMessageEvent;
        OcurredAt = DateTime.UtcNow; 
        processedAt = null; 
    }
}
