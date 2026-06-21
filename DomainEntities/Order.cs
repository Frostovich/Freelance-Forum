namespace forum.DomainEntities;
using System.Collections.Generic;
using System.Linq;

public class Order : Entity
{
    public Guid CustomerId { get; private set; }
    public int OrderIds {get; private set;}
    public decimal Price { get; private set; }
    public OrderStatus OrderStatus { get; private set; }
    public decimal TotalAmountInOrder { get; private set; }
    public DateTime CreatedAt { get; private set; }


    private readonly List<OrderItem> _orderItems = new();
    public IReadOnlyCollection<OrderItem> OrderItems => _orderItems.AsReadOnly();
    //private readonly List<Product> _products = new();
    //public IReadOnlyCollection<Product> Products => _products.AsReadOnly();


    // ВНИМАНИЕ: User никогда не присваивался ни в одном конструкторе.
    // Если навигационное свойство реально нужно (например, для EF Include),
    // сделай его nullable (`User?`), либо удали — у тебя уже есть CustomerId,
    // и агрегату Order не обязательно знать про весь объект User.
    public User? User { get; private set; }

    private readonly List<IDomainEvent> _domainEvents = new();
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();


    private Order(Guid id, Guid customerId, DateTime createdAt) : base(id)
    {
        CustomerId = customerId;
        CreatedAt = createdAt;
        OrderStatus = OrderStatus.Pending;
        TotalAmountInOrder = 0; // Изначально заказ пустой, сумма 0
    }


    //Use cases 
    public static Order Create(Guid customerId)
    {
        var orderId = Guid.NewGuid();
        var createdAt = DateTime.UtcNow;

        var order = new Order(orderId, customerId, createdAt);

        // Фабрика гарантирует, что событие создания создается ОДИН раз в момент рождения объекта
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

        // ВНИМАНИЕ: сравнение шло по o.Id == orderItem.Id — но каждый новый
        // OrderItem, созданный снаружи, получает свой собственный Guid, поэтому
        // эта ветка практически никогда не срабатывала. Сравнивать нужно по
        // ProductId (идентичность товара), а не по Id строки заказа.
        // Если у твоего OrderItem поле называется иначе — поправь название ниже.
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

    // Добавлен метод подтверждения заказа — раньше OrderStatus мог быть только
    // Pending или Cancelled, не было способа перевести заказ "вперёд" по жизненному циклу.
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

    // Без этого метода события будут копиться в _domainEvents при каждой
    // повторной загрузке агрегата из репозитория и могут переотправляться повторно.
    // Вызывать после того, как UnitOfWork/издатель событий забрал DomainEvents.
    public void ClearDomainEvents()
    {
        _domainEvents.Clear();
    }

    // Конструктор для ef core
    protected Order() { }

}