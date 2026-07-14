namespace forum.DomainEntities.Aggregate.Order;
using System.Collections.Generic;
using System.Linq;
using forum.DomainEntities.Aggregate.Order.OrderValueObjects;
using forum.DomainEntities.EntityStatus;

public class Order : Entity
{
    public Guid CustomerId { get; private set; }

    public decimal Price { get; private set; }
    public OrderStatus OrderStatus { get; private set; }
    public decimal TotalAmountInOrder { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private readonly List<OrderItem> _orderItems = new();
    public IReadOnlyCollection<OrderItem> OrderItems => _orderItems.AsReadOnly();

    public User? User { get; private set; }

    private readonly List<IDomainEvent> _domainEvents = new();
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    private Order(Guid id, Guid customerId, DateTime createdAt) : base(id)
    {
        CustomerId = customerId;
        CreatedAt = createdAt;
        OrderStatus = OrderStatus.Pending;
        TotalAmountInOrder = 0;
    }

    public static Order Create(Guid customerId)
    {
        var orderId = Guid.NewGuid();
        var createdAt = DateTime.UtcNow;
        var order = new Order(orderId, customerId, createdAt);
        order._domainEvents.Add(new OrderCreatedEvent(orderId, createdAt, customerId));
        return order;
    }

    private void RecalculateTotalAmountInOrder()
    {
        TotalAmountInOrder = _orderItems.Sum(item => item.OrderPrice * item.Quantity);
    }

    public void AddOrderItem(OrderItem orderItem)
    {
        if (orderItem is null)
            throw new ArgumentNullException(nameof(orderItem));

        if (OrderStatus != OrderStatus.Pending)
            throw new InvalidOperationException("Можно добавлять товары только в необработанный заказ.");

        var existingOrderItem = _orderItems.FirstOrDefault(o => o.ProductId == orderItem.ProductId);
        if (existingOrderItem != null)
        {
            existingOrderItem.UpdateQuantity(existingOrderItem.Quantity + orderItem.Quantity);
        }
        else
        {
            _orderItems.Add(orderItem);
        }

        RecalculateTotalAmountInOrder();
    }

    public void RemoveOrderItem(Guid orderItemId)
    {
        if (OrderStatus != OrderStatus.Pending)
            throw new InvalidOperationException("Нельзя изменять состав готового заказа.");

        var item = _orderItems.FirstOrDefault(x => x.Id == orderItemId);
        if (item != null)
        {
            _orderItems.Remove(item);
            RecalculateTotalAmountInOrder();
            _domainEvents.Add(new OrderItemIsCancelled(Id, DateTime.UtcNow));
        }
    }

    public void Confirm()
    {
        if (OrderStatus != OrderStatus.Pending)
            throw new InvalidOperationException("Подтвердить можно только заказ в статусе Pending.");

        if (!_orderItems.Any())
            throw new InvalidOperationException("Нельзя подтвердить пустой заказ.");

        OrderStatus = OrderStatus.Confirmed;
    }

    public void CancelOrder()
    {
        if (OrderStatus == OrderStatus.Pending)
        {
            OrderStatus = OrderStatus.Cancelled;
            _domainEvents.Add(new DeleteOrder(Id, DateTime.UtcNow));
        }
    }

    public void ClearDomainEvents()
    {
        _domainEvents.Clear();
    }

    protected Order() { }
}