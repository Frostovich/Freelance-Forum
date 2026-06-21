using forum.DomainEntities;



namespace forum.DomainEntities;


public class User : Entity
{
    public int Id { get; set; }
    public string Username { get; set; }
    public ICollection<Topic> Topics { get; set; }
    public ICollection<Messages>  Messages { get; set; }
    public ICollection<Order> Orders { get; private set; }

}