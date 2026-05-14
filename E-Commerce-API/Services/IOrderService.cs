using E_Commerce_API.Models.DTOs;

namespace E_Commerce_API.Services
{
    public interface IOrderService
    {
        Task<bool> CreateOrderAsync(OrderRequest orderRequest);
    }
}
