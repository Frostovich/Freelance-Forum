using forum.DomainEntities.Aggregate.Product;
using forum.DomainEntities.IRepositories.Product;
using Microsoft.EntityFrameworkCore;

namespace forum.Application._Repo;
using forum.Application.ApplicationUnitOfWork;
public class ProductRepository(Dbcontext dbcontext, UnitOfWork unitoffWork) : IProductRepository
{
    private readonly Dbcontext _dbcontext = dbcontext;
    private readonly UnitOfWork _unitOfWork = unitoffWork;
    public async Task<Product> CreateProductAsync(Product product, CancellationToken cancellationToken)
    {
        _dbcontext.Products.Add(product);
        await _unitOfWork.SaveCommitAsync(cancellationToken);
        return product;
    }

    public async Task<bool> ExistProductIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _dbcontext.Set<Product>()
            .AnyAsync(p => p.Id == id, cancellationToken);
    }

    public async Task<Product> GetProductByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await  _dbcontext.Set<Product>().FindAsync(id, cancellationToken);
    }


}