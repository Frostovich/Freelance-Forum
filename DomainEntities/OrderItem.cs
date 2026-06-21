namespace forum.DomainEntities;

public class OrderItem : Entity
{
    public Product Products { get; private set; }
    public Guid OrderId { get; private set; }
    public Guid ProductId { get; private set; } = Guid.NewGuid();
    public Guid ProductIdFK { get; private set; }
    public decimal
        OrderPrice { get; private set; }
    
    //свойства копии product для дублов 
    public string Name { get; private set; }
    public int productId { get; private set; }
    public string Description { get; private set; }
    public int Quantity { get; private set; }

    public OrderItem(Guid productId, decimal orderPrice, int quantity) : base(Guid.NewGuid())
    {
        if 
            (Quantity < 0) 
            throw new ArgumentException("Quantity cannot be negative");
        if 
            (OrderPrice < 0) 
            throw new ArgumentException("OrderPrice cannot be negative");
        ProductId = productId;
        OrderPrice = orderPrice;
        Quantity = quantity;
        
    }

    public void UpdateQuantity(int quantity)
    {
        if (quantity < 0)
            throw new ArgumentException("Quantity cannot be negative");
        Quantity = quantity;
    }

    public OrderItem() : base(Guid.Empty)
    {
    }

    
    public Order order { get; private set; }
}