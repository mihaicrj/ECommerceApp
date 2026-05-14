using E_Commerce_API.Models.Domain;
using Microsoft.Data.SqlClient;

namespace E_Commerce_API.Data.Repositories
{
    public class OrderItemRepository : IOrderItemRepository
    {
        private readonly ISqlDbConnectionFactory _connectionFactory;

        public OrderItemRepository(ISqlDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<bool> CreateOrderItemAsync(OrderItem item)
        {
            using var connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            var sql=@"INSERT INTO OrderItems (OrderId, ProductId, Quantity, PriceAtOrder)
                   VALUES (@OrderId, @ProductId, @Quantity, @PriceAtOrder);";

            using var cmd = new SqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@OrderId", item.OrderId);
            cmd.Parameters.AddWithValue("@ProductId", item.ProductId);
            cmd.Parameters.AddWithValue("@Quantity", item.Quantity);
            cmd.Parameters.AddWithValue("@PriceAtOrder", item.PriceAtOrder);

            var result = await cmd.ExecuteNonQueryAsync();
            return result > 0;
        }

        public async Task<bool> CreateOrderItemsAsync(IEnumerable<OrderItem> orderItems)
        {
            using var connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            using var transaction = connection.BeginTransaction();

            try
            {
                foreach (var item in orderItems)
                {
                    var sql = @"INSERT INTO OrderItems (OrderId, ProductId, Quantity, PriceAtOrder)
                                VALUES (@OrderId, @ProductId, @Quantity, @PriceAtOrder);";
                    using var cmd = new SqlCommand(sql, connection, transaction);
                    cmd.Parameters.AddWithValue("@OrderId", item.OrderId);
                    cmd.Parameters.AddWithValue("@ProductId", item.ProductId);
                    cmd.Parameters.AddWithValue("@Quantity", item.Quantity);
                    cmd.Parameters.AddWithValue("@PriceAtOrder", item.PriceAtOrder);
                    await cmd.ExecuteNonQueryAsync();
                }
                await transaction.CommitAsync();
                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                return false;
            }
            

        }

        public async Task<OrderItem?> GetOrderItemByIdAsync(int id)
        {
            using var connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            var sql = @"SELECT Id, OrderId, ProductId, Quantity, PriceAtOrder
                        FROM OrderItems
                        WHERE Id = @Id;";

            using var cmd = new SqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@Id", id);

            using var reader = await cmd.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new OrderItem
                {
                    Id = reader.GetInt32(0),
                    OrderId = reader.GetInt32(reader.GetOrdinal("OrderId")),
                    ProductId = reader.GetInt32(reader.GetOrdinal("ProductId")),
                    Quantity = reader.GetInt32(reader.GetOrdinal("Quantity")),
                    PriceAtOrder = reader.GetDecimal(reader.GetOrdinal("PriceAtOrder"))
                };
            }
            return null;
        }

        public async Task<IEnumerable<OrderItem>> GetOrderItemsByOrderIdAsync(int orderId)
        {
            using var connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            var sql = @"SELECT Id, OrderId, ProductId, Quantity, PriceAtOrder
                        FROM OrderItems
                        WHERE OrderId = @OrderId;";

            using var cmd = new SqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@OrderId", orderId);

            using var reader = await cmd.ExecuteReaderAsync();

            var orderItems = new List<OrderItem>();
            while (await reader.ReadAsync())
            {
                orderItems.Add(new OrderItem
                {
                    Id = reader.GetInt32(0),
                    OrderId = reader.GetInt32(1),
                    ProductId = reader.GetInt32(2),
                    Quantity = reader.GetInt32(3),
                    PriceAtOrder = reader.GetDecimal(4)
                });
            }
            return orderItems;
        }
    }
}
