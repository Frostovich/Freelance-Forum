using forum.DomainEntities;
using forum.DomainEntities.IRepositories.Product;
using Wolverine;
using forum.DomainEntities.Aggregate.Product;
namespace forum.Application.ApplicationHandlers;

public class ProductCommandHandler
{
    private readonly IMessageBus _bus;
    private  readonly IProductRepository _productRepository;

    public ProductCommandHandler(IProductRepository productRepository,  IMessageBus bus)
    {
        _productRepository = productRepository;
        _bus = bus;
    }

    public async Task<CreatedProductEvent> ProductHandler(
        string nameOfProduct, 
        string descriptionOfProduct, 
        decimal priceOfProduct,
        IMessageBus bus, 
        CancellationToken ct)
    {
        
        var productId = Guid.NewGuid();

        
        var create = Product.Create(productId, nameOfProduct, descriptionOfProduct, priceOfProduct);
        
        
        await _productRepository.CreateProductAsync(create, ct);
        
        
        var productEvent = create.DomainEvents.OfType<CreatedProductEvent>().First();
        await _bus.PublishAsync(productEvent);
        
        return productEvent;
    }
}

