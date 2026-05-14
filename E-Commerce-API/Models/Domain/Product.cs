namespace E_Commerce_API.Models.Domain
{
    public class Product
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public required string Description { get; set; }
        public decimal Price { get; set; }
        public string? ImgUrl { get; set; } = null;
    }
}
