namespace E_Commerce_API.Models.DTOs
{
    public class OrderRequest
    {
        public required string Address { get; set; }
        public IEnumerable<OrderItemDto> OrderItems { get; set; } = Enumerable.Empty<OrderItemDto>();
    }
}
