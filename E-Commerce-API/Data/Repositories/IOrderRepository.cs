using E_Commerce_API.Models.Domain;

namespace E_Commerce_API.Data.Repositories
{
    public interface IOrderRepository
    {
        Task<IEnumerable<Order>> GetOrdersByUserIdAsync(int userId);
        Task<Order?> GetOrderByIdAsync(int id);
        Task<int?> CreateOrderAsync(Order order);
    }
}
