namespace forum.DomainEntities.IRepositories.Product;

public interface IProductRepository
{
    public Task<Aggregate.Product.Product> CreateProductAsync(Aggregate.Product.Product product, CancellationToken cancellationToken);
    public Task<bool> ExistProductIdAsync(Guid id, CancellationToken cancellationToken);
    public Task<Aggregate.Product.Product> GetProductByIdAsync(Guid id, CancellationToken cancellationToken);
}