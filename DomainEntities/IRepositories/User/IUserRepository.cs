namespace forum.DomainEntities.IRepositories.User;

public interface IUserRepository
{
    Task<bool> UserExistsAsync(Guid userId, CancellationToken ct);
    Task<DomainEntities.User?> GetByIdAsync(Guid userId, CancellationToken ct);
    Task<DomainEntities.User> Create(DomainEntities.User user, CancellationToken ct);
}