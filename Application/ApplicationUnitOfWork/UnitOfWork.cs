
using Microsoft.EntityFrameworkCore;

namespace forum.Application.ApplicationUnitOfWork;
using DomainEntities;
public class UnitOfWork : IUnitOfWork
{
    private readonly Dbcontext _dbContext;

    public UnitOfWork(Dbcontext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<int> SaveCommitAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.SaveChangesAsync(cancellationToken);
    }
}