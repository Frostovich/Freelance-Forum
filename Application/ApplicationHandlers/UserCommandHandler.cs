using forum.Application.InfrastructureContracts;
using forum.Application.Outbox.OutboxCreator;
using forum.DomainEntities.IRepositories.User;
using forum.DomainEntities;
using Wolverine;
namespace forum.Application.ApplicationHandlers;

public class RegisterUserHandler
{
    private readonly CreateOutbox _outbox;

    public RegisterUserHandler(CreateOutbox outbox)
    {
        _outbox = outbox;
    }
  public async Task<IntegrationUserContract> Handle(
      UserCreatedEvent @event,
      IUserRepository repository,
      IMessageBus bus,
      CancellationToken ct)
  {
      await repository.UserExistsAsync(@event.Id, ct);
      
      var email = Email.Create(@event.Email.Value);
      var password = Password.Create(@event.Password.UserPassword);
      var user = User.Create(@event.Username, email, password);
      await repository.Create(user, ct);
      
      
      var integrationUserContract = new IntegrationUserContract(
          Id: @event.Id, Username: user.Username, Email: email.Value, IsEmailConfirmed: false);
        _outbox.Enqueue(integrationUserContract);
        
          await bus.PublishAsync(integrationUserContract);
          return new IntegrationUserContract(integrationUserContract.Id, integrationUserContract.Username,integrationUserContract.Email,
              IsEmailConfirmed: false);
          //return new UserCreatedEvent(user.Id, user.Username, DateTime.UtcNow, Email.Create(email.Value), Password.Create(password.UserPassword));
  }
}