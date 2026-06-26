using forum.DomainEntities.Aggregate.Product;
using forum.DomainEntities.IRepositories.Product;

namespace forum.Application._Repo;
using forum.Application.ApplicationUnitOfWork;
public class ProductRepository(Dbcontext dbcontext, UnitOfWork unitoffWork) : IProductRepository
{
    private readonly Dbcontext _dbcontext = dbcontext;
    private readonly UnitOfWork _unitOfWork = unitoffWork;
    public async Task<Product> CreateProductAsync(Product product, CancellationToken cancellationToken)
    {
        var create = await _dbcontext.AddAsync(product);
        await _unitOfWork.SaveCommitAsync(cancellationToken);
        return await Task.FromResult(create.Entity);
    }
}