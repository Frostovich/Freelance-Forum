using Microsoft.AspNetCore.Mvc;
using forum.Application.ApplicationHandlers;
using FluentValidation;
using forum.Presentation.DTO_s.Order;

namespace forum.Presentation.Controllers.Order;

[ApiController]
[Route("Orders")]
public class OrderController : ControllerBase
{
    private readonly OrderCommandHandler _handler;
    private readonly ILogger<OrderController> _logger;
    private readonly IValidator<OrderDto> _validator;

    public OrderController(OrderCommandHandler handler, ILogger<OrderController> logger, IValidator<OrderDto> validator)
    {
        _handler = handler;
        _logger = logger;
        _validator = validator;
    }

    [HttpPost]
    public async Task<IActionResult> CreateOrder([FromBody] OrderDto order, CancellationToken ct = default)
    {
        if (order == null) return BadRequest("Тело запроса не может быть пустым.");


        var validationResult = await _validator.ValidateAsync(order, ct);
        if (!validationResult.IsValid)
            return BadRequest(validationResult.Errors.Select(e => e.ErrorMessage));

        var createdEvent = await _handler.Handle(new CreateOrderCommand(order.CustomerId!.Value), ct);


        return Ok(new { Id = createdEvent.OrderId, CreatedAt = createdEvent.CreatedAt });
    }
}