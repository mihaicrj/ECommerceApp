using E_Commerce_API.Models.Domain;

namespace E_Commerce_API.Data.Repositories
{
    public interface IOrderItemRepository
    {
        Task<IEnumerable<OrderItem>> GetOrderItemsByOrderIdAsync(int orderId);
        Task<OrderItem?> GetOrderItemByIdAsync(int id);
        Task<bool> CreateOrderItemAsync(OrderItem item);
        Task<bool> CreateOrderItemsAsync(IEnumerable<OrderItem> orderItems);
    }
}
