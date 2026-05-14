namespace E_Commerce_API.Models.DTOs
{
    public class LoginDto
    {
        public required string Token { get; set; }
        public required string Email { get; set; }
        public required string Name { get; set; }
    }
}
