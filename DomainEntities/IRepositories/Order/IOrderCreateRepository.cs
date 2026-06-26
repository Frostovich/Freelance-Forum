using forum.DomainEntities.Aggregate.Order.OrderValueObjects;

namespace forum.DomainEntities.IRepositories.Order;

public interface IOrderCreateRepository
{
    Task<Aggregate.Order.Order> CreateOrderAsync(Aggregate.Order.Order order,  CancellationToken ct);
    Task<OrderItem> CancelOrderItemAsync(OrderItem order, CancellationToken ct);
}