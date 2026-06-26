using forum.DomainEntities.DomainExceptions;
using forum.DomainEntities.EntityStatus;
using forum.DomainEntities.Aggregate.Order.OrderValueObjects;
namespace forum.DomainEntities.Aggregate.Product;



public class Product : AggregateRoot
{

    public decimal Price { get; private set; }
    public string Name { get; private set; }
    public string Description { get; private set; }

    public ProductStatus ProductStatus { get; private set; }


    private Product(Guid id, string name, string description, decimal price) : base(id)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentNullException(nameof(name));
        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentNullException(nameof(description));
        if (price < 0)
            throw new ArgumentOutOfRangeException(nameof(price));

        Name = name;
        Description = description;
        Price = price;
    }
    //main фабрика проекта.
    public static Product Create(Guid id, string name, string description, decimal price)
    {
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(description))
            throw new ArgumentNullException();
        var product = new Product(id, name, description, price);
        product.RaiseDomainEvent(new CreatedProductEvent(id, name, description, price));
        return product;
    }

    public void UpdateProduct(Guid id, string name, string description)
    {
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(description))
            throw new ArgumentNullException();
        if (ProductStatus == ProductStatus.IsArchived)
            throw new ArchivedProductCantBeUpdated(id, name, description);


        if (name.Length > 500 || description.Length > 500)
            throw new ArgumentOutOfRangeException(nameof(name), "Имя или описание превышают допустимую длину (100 символов).");

        Name = name;
        Description = description;
        RaiseDomainEvent(new UpdateProductEvent(id, name, description));

    }

    protected Product(){}

    public OrderItem? OrderItem { get; private set; }
}
