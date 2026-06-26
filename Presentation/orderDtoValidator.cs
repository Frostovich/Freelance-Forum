using FluentValidation;
using forum.Presentation.DTO_s;
using forum.Presentation.DTO_s.Order;

namespace forum.Presentation;

public class OrderDtoValidator : AbstractValidator<OrderDto>
{
    public OrderDtoValidator()
    {
        RuleFor(x => x.CustomerId)
            .NotNull()
            .WithMessage("CustomerId обязателен.")
            .NotEqual(Guid.Empty)
            .WithMessage("CustomerId не может быть пустым Guid.");
    }
}