using forum.Application.ApplicationUnitOfWork;
using forum.DomainEntities;
using Microsoft.EntityFrameworkCore;
using forum.DomainEntities.IRepositories.User;
namespace forum.Application._Repo;

public class UserRepository : IUserRepository
{
    private readonly Dbcontext _dbContext;
    private readonly ILogger<UserRepository> _logger;
    private readonly UnitOfWork _unitOfWork;

    public UserRepository(Dbcontext dbContext, ILogger<UserRepository> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
        _unitOfWork = new UnitOfWork(dbContext);
    }

    public async Task<bool> UserExistsAsync(Guid userId, CancellationToken ct)
    {
        try
        {
            return await _dbContext.Set<User>().AnyAsync(u => u.Id == userId, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            throw;
        }
    }

    public async Task<User?> GetByIdAsync(Guid userId, CancellationToken ct)
    {
        try
        {
            return await _dbContext.Set<User>().FirstOrDefaultAsync(u => u.Id == userId, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            throw;
        }
    }

    public  async Task<User> Create(User user, CancellationToken ct)
    {
        try
        {
            var create = _dbContext.Set<User>().Add(user);
            await _unitOfWork.SaveCommitAsync(ct);
            return await Task.FromResult(create.Entity);

        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            throw;
            
        }
    }
}