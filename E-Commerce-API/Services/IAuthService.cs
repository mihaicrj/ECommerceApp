using E_Commerce_API.Models.DTOs;

namespace E_Commerce_API.Services
{
    public interface IAuthService
    {
        Task<bool> RegisterAsync(RegisterRequest request);
        Task<LoginDto?> LoginAsync(LoginRequest request);
    }
}
