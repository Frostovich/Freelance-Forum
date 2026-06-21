namespace forum.DomainEntities;

public interface IOrderCreateRepository
{
    Task<Order> CreateOrderAsync(Order order,  CancellationToken ct);
    Task<OrderItem> CancelOrderItemAsync(OrderItem order, CancellationToken ct);
}