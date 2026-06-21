namespace forum.DomainEntities;

public interface IProductRepository
{
    public Task<Product> CreateProductAsync(Product product, CancellationToken cancellationToken);
}