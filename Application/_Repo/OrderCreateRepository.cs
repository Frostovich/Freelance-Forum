using forum.Application.ApplicationUnitOfWork;

using forum.DomainEntities.IRepositories.Order;
using forum.DomainEntities.Aggregate.Order;
using forum.DomainEntities.Aggregate.Order.OrderValueObjects;
namespace forum.Application._Repo;

public class OrderCreateRepository : IOrderCreateRepository
{
    private readonly UnitOfWork _unitOfWork;
    private readonly Dbcontext _dbContext;
    private readonly ILogger<OrderCreateRepository> _logger;

    public OrderCreateRepository(Dbcontext dbContext, ILogger<OrderCreateRepository> logger,  UnitOfWork unitOfWork)
    {
        _dbContext = dbContext;
        _logger = logger;
        _unitOfWork = unitOfWork;
    }


    public async Task<Order> CreateOrderAsync(Order order, CancellationToken ct)
    {
        try
        {
            var entry = _dbContext.Set<Order>().Add(order);
            await _unitOfWork.SaveCommitAsync(ct);
            return entry.Entity;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            throw;
        }

    }

    
    public async Task<OrderItem> CancelOrderItemAsync(OrderItem orderItem, CancellationToken ct)
    {
        try
        {
            var entry = _dbContext.Set<OrderItem>().Remove(orderItem);
            await _unitOfWork.SaveCommitAsync(ct);


            return entry.Entity;

        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            throw;
        }

    }

}