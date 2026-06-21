using forum.DomainEntities;
using forum.Application._Repo;
using Wolverine;
namespace forum.Application.ApplicationHandlers;

public  class OrderCommandHandler
{
    private readonly OrderCreateRepository _orderCreateRepository;
    private readonly IMessageBus _bus;

    public OrderCommandHandler(OrderCreateRepository orderCreateRepository, IMessageBus bus)
    {
        _orderCreateRepository = orderCreateRepository;
        _bus = bus;
    }


    public async Task<OrderCreatedEvent> Handle(CreateOrderCommand command, CancellationToken ct)
    {
        var order = Order.Create(command.CustomerId);
        await _orderCreateRepository.CreateOrderAsync(order, ct);
        
        var orderCreatedEvent = order.DomainEvents.OfType<OrderCreatedEvent>().First();
        
        await _bus.PublishAsync(orderCreatedEvent);

        order.ClearDomainEvents();

        return orderCreatedEvent;
    }


}


public record CreateOrderCommand(Guid CustomerId);
