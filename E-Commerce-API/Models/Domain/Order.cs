namespace E_Commerce_API.Models.Domain
{
    public class Order
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.Now;
        public decimal TotalPrice { get; set; }
        public required string Address { get; set; }
        public IEnumerable<OrderItem>? OrderItems { get; set; }
    }
}
