namespace forum.DomainEntities.IRepositories.Product;

public interface IProductRepository
{
    public Task<Aggregate.Product.Product> CreateProductAsync(Aggregate.Product.Product product, CancellationToken cancellationToken);
}