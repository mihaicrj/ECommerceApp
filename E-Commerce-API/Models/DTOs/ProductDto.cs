namespace E_Commerce_API.Models.DTOs
{
    public class ProductDto
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public required string Description { get; set; }
        public decimal Price { get; set; }
        public string? ImgUrl { get; set; } = null;
    }
}
