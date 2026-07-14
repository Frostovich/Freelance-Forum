using forum.DomainEntities.Aggregate.Topic;

namespace forum.DomainEntities;


public class Messages
{
    public Guid MessageId { get; set; }
    public Guid UserId { get; set; }
    public string message { get; set; }
    public DateTime CreatedOn { get; set; }
    public Topic Topic { get; set; }
    public User User { get; set; }
}