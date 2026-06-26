using forum.DomainEntities;
using forum.Application._Repo;
using Wolverine;
using forum.DomainEntities.IRepositories.User;
using forum.DomainEntities.Aggregate.Order;
using forum.DomainEntities.IRepositories.Order;

namespace forum.Application.ApplicationHandlers;

public  class OrderCommandHandler
{
    private readonly IOrderCreateRepository _orderCreateRepository;
    private readonly IUserRepository _userRepository;
    private readonly IMessageBus _bus;
    public OrderCommandHandler(IOrderCreateRepository orderCreateRepository, IUserRepository userRepository, IMessageBus bus)
    {
        _orderCreateRepository = orderCreateRepository;
        _userRepository = userRepository;
        _bus = bus;
    }
    
    public async Task<OrderCreatedEvent> Handle(CreateOrderCommand command, CancellationToken ct)
    {
        var userExists = await _userRepository.UserExistsAsync(command.CustomerId, ct);
        if (!userExists)
            throw new ArgumentException($"Пользователь с Id {command.CustomerId} не найден.");

        var order = Order.Create(command.CustomerId);
        await _orderCreateRepository.CreateOrderAsync(order, ct);
        
        var orderCreatedEvent = order.DomainEvents.OfType<OrderCreatedEvent>().First();
        
        await _bus.PublishAsync(orderCreatedEvent);

        order.ClearDomainEvents();

        return orderCreatedEvent;
    }
}

public record CreateOrderCommand(Guid CustomerId);