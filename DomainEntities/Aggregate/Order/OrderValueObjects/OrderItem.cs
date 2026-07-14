namespace forum.DomainEntities.Aggregate.Order.OrderValueObjects;

public class OrderItem : Entity
{

    public Product.Product Products { get; private set; }

    public Guid Id { get; private set; }
    public Guid FK_id { get; private set; }
    public Guid ProductId { get; private set; } 


    public decimal OrderPrice { get; private set; }

    // public string Name { get; private set; }
    // public string Description { get; private set; }

    public int Quantity { get; private set; }

    public OrderItem(Guid productId, decimal orderPrice, int quantity) : base(Guid.NewGuid())
    {
        if 
            (quantity < 0) 
            throw new ArgumentException("Quantity cannot be negative");
        if 
            (orderPrice < 0) 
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

}
