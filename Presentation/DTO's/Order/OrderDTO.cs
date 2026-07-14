namespace forum.Presentation.DTO_s.Order;


public record OrderDto
{
    public Guid? CustomerId { get; set; }
    public Guid ProductId { get; set; }
}