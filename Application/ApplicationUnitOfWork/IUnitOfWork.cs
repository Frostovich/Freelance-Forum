namespace forum.Application.ApplicationUnitOfWork;

public interface IUnitOfWork
{
    Task<int> SaveCommitAsync(CancellationToken cancellationToken = default);
}