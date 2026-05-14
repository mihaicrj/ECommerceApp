using System.Security.Claims;
using E_Commerce_API.Data.Repositories;
using E_Commerce_API.Models.Domain;
using E_Commerce_API.Models.DTOs;

namespace E_Commerce_API.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IOrderItemRepository _orderItemRepository;
        private readonly IProductRepository _productRepository;
        private readonly IHttpContextAccessor _contextAccessor;

        public OrderService(IOrderRepository orderRepository, IOrderItemRepository orderItemRepository, IProductRepository productRepository, IHttpContextAccessor contextAccessor)
        {
            _orderRepository = orderRepository;
            _orderItemRepository = orderItemRepository;
            _productRepository = productRepository;
            _contextAccessor = contextAccessor;
        }

        public async Task<bool> CreateOrderAsync(OrderRequest orderRequest)
        {
            var productIds = orderRequest.OrderItems.Select(o => o.ProductId).ToList();

            var products = await _productRepository.GetProductsByIdsAsync(productIds);
            var productDict = products.ToDictionary(p => p.Id, p => p);

            decimal totalAmount = 0;

            orderRequest.OrderItems.ToList().ForEach(item =>
            {
                if (productDict.TryGetValue(item.ProductId, out var product))
                {
                    totalAmount += product.Price * item.Quantity;
                }
            });
            var userId = int.Parse(_contextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? throw new Exception("User not authenticated"));
            var orderId = await _orderRepository.CreateOrderAsync(new Order
            {
                UserId = userId,
                TotalPrice = totalAmount,
                Address = orderRequest.Address
            });

            IEnumerable<OrderItem> orderItemsToCreate = orderRequest.OrderItems.Select(item =>
            {
                if (productDict.TryGetValue(item.ProductId, out var product))
                {
                    return new OrderItem
                    {
                        OrderId = (int)orderId,
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        PriceAtOrder = product.Price
                    };
                }
                throw new Exception($"Product with ID {item.ProductId} not found");
            });

            return await _orderItemRepository.CreateOrderItemsAsync(orderItemsToCreate);
        }
    }
}
