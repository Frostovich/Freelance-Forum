using Microsoft.AspNetCore.Mvc;
using forum.Application.ApplicationHandlers;
using forum.DomainEntities;
using forum.Presentation.DTO_s;
using Wolverine;

namespace forum.Presentation.Controllers;
[ApiController]
[Route("Products")]
public class ProductController : ControllerBase
{
    private readonly ProductCommandHandler _handler;
    private readonly ILogger<ProductController> _logger;
    public ProductController(ProductCommandHandler handler,  ILogger<ProductController> logger)
    {
        _handler = handler;
        _logger =  logger;
    }
    [HttpPost]
    public async Task<IActionResult> CreateProduct(
        [FromBody] ProductDto product,
        [FromServices] IMessageBus bus,
        CancellationToken ct = default)
    {
        if (product == null) return BadRequest("Тело запроса не может быть пустым.");

        if (!ModelState.IsValid) return BadRequest("Данные продукта не указаны");

        // ВНИМАНИЕ: было "var productId = await _handler.ProductHandler(...)" —
        // переменная называлась productId, но на самом деле содержала весь
        // объект CreatedProductEvent. Переименовал в соответствии с реальным типом.
        var createdEvent = await _handler.ProductHandler(
            product.Name, product.Description, product.Price, bus, ct);

        // ВНИМАНИЕ: раньше клиенту API отдавался доменный объект CreatedProductEvent
        // напрямую. Это утечка домена в presentation-слой — лучше явно отдавать
        // Id созданного продукта (или отдельный response-DTO), а не внутреннее
        // доменное событие.
        return Ok(new { Id = createdEvent.Id });

        // ВНИМАНИЕ: убран блок "catch (Exception ex) { throw; }" — он ничего
        // не делал, кроме бесполезного перехвата и немедленного повторного
        // выброса того же исключения. Если нужна единая обработка ошибок —
        // лучше завести global exception handling middleware
        // (app.UseExceptionHandler(...) в Program.cs), а не try/catch в каждом
        // контроллере.
    }
}