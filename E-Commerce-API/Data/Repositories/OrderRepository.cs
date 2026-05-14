using E_Commerce_API.Models.Domain;
using Microsoft.Data.SqlClient;

namespace E_Commerce_API.Data.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly ISqlDbConnectionFactory _connectionFactory;

        public OrderRepository(ISqlDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<int?> CreateOrderAsync(Order order)
        {
            using var connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();
            
            var sql= @"
                INSERT INTO Orders (UserId, OrderDate, TotalPrice, Address)
                VALUES (@UserId, @OrderDate, @TotalPrice, @Address);
                SELECT CAST(SCOPE_IDENTITY() as int)";
            
            using var cmd=new SqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@UserId", order.UserId);
            cmd.Parameters.AddWithValue("@OrderDate", order.OrderDate);
            cmd.Parameters.AddWithValue("@TotalPrice", order.TotalPrice);
            cmd.Parameters.AddWithValue("@Address", order.Address);

            return (int?)await cmd.ExecuteScalarAsync();
        }

        public async Task<Order?> GetOrderByIdAsync(int id)
        {
            using var connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            var sql= "SELECT Id, UserId, OrderDate, TotalPrice FROM Orders WHERE Id = @Id";

            using var cmd = new SqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@Id", id);

            using var reader = await cmd.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new Order
                {
                    Id = reader.GetInt32(0),
                    UserId = reader.GetInt32(1),
                    OrderDate = reader.GetDateTime(2),
                    TotalPrice = reader.GetDecimal(3),
                    Address = reader.GetString(4)

                };
            }

            return null;
        }

        public async Task<IEnumerable<Order>> GetOrdersByUserIdAsync(int userId)
        {
            using var connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            var sql= "SELECT Id, UserId, OrderDate, TotalPrice FROM Orders WHERE UserId = @UserId";

            using var cmd= new SqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@UserId", userId);

            using var reader = await cmd.ExecuteReaderAsync();

            var orders = new List<Order>();
            while(await reader.ReadAsync())
            {
                orders.Add(new Order
                {
                    Id = reader.GetInt32(0),
                    UserId = reader.GetInt32(1),
                    OrderDate = reader.GetDateTime(2),
                    TotalPrice = reader.GetDecimal(3),
                    Address = reader.GetString(4)
                });
            }
            return orders;
        }
    }
}
