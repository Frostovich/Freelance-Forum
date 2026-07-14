using forum.Application.ApplicationHandlers;
using forum.DomainEntities;
using Microsoft.AspNetCore.Mvc;
using forum.DomainEntities.DomainHashService;
using forum.DomainEntities.IRepositories.User;
using Wolverine;
namespace forum.Presentation.Controllers.User;

[ApiController]
[Route("/user")]
public class UserController : ControllerBase
{
    private readonly ILogger<UserController> _logger;
    private static RegisterUserHandler _registerUserHandler;
    

    public UserController(ILogger<UserController> logger, RegisterUserHandler registerUserHandler)
    {
        _logger = logger;
        _registerUserHandler = registerUserHandler;
    }


    [HttpPost]
    public async Task<IActionResult> CreateUser
    (UserCreatedEvent command
        , [FromServices] IMessageBus bus,
        CancellationToken cancellationToken
        , IUserRepository userRepository)
    {
        try
        {
            var userEvent =
                await _registerUserHandler.Handle(command, userRepository, bus, cancellationToken);
            return Ok(new());
        }
        catch (Exception ex)
        {
            _logger.LogInformation(ex.ToString());
            throw;
        }
    }
}