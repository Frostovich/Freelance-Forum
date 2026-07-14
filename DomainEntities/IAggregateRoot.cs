using forum.DomainEntities.DomainHashService;

namespace forum.DomainEntities;
using System.Collections.Generic;
public interface IDomainEvent {}
public interface IAggregateRoot {}
public record  UserCreatedEvent(Guid Id, string Username, DateTime createdAt, Email Email, Password Password) :  IDomainEvent;
public record UpdateProductEvent(Guid Id, string Name, string Description) : IDomainEvent;
public record CreatedProductEvent(Guid Id, string Name, string Description, decimal Price) : IDomainEvent;
public record OrderCreatedEvent(Guid OrderId, DateTime CreatedAt, Guid CustomerId) : IDomainEvent;
public  record OrderItemIsCancelled(Guid OrderId, DateTime CancelledAt) : IDomainEvent;
public record DeleteOrder(Guid OrderId, DateTime DeletedATime) : IDomainEvent;
public abstract class AggregateRoot : Entity, IAggregateRoot
{
    private readonly List<IDomainEvent> _domainEvents = new();
    protected AggregateRoot(Guid id) : base(id)
    {
    }


    protected AggregateRoot()
    {
    }

    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    protected void RaiseDomainEvent(IDomainEvent domainEvent)
    {
        _domainEvents.Add(domainEvent);
    }

    // Аналогично Order — без очистки события будут копиться при повторной
    // загрузке агрегата из репозитория.
    public void ClearDomainEvents()
    {
        _domainEvents.Clear();
    }

}