using E_Commerce_API.Models.Domain;
using Microsoft.Data.SqlClient;

namespace E_Commerce_API.Data.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly ISqlDbConnectionFactory _dbConnectionFactory;

        public ProductRepository(ISqlDbConnectionFactory dbConnectionFactory)
        {
            _dbConnectionFactory = dbConnectionFactory;
        }

        public async Task<IEnumerable<Product>> GetAllProductsAsync()
        {
            using var connection = _dbConnectionFactory.CreateConnection();
            await connection.OpenAsync();

            var sql = "SELECT Id, Name, Description, Price, ImgUrl FROM Products";
            using var cmd = new SqlCommand(sql, connection);

            using var reader = await cmd.ExecuteReaderAsync();
            var products = new List<Product>();
            while (await reader.ReadAsync())
                products.Add(new Product
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Description = reader.GetString(2),
                    Price = reader.GetDecimal(3),
                    ImgUrl = reader.IsDBNull(4) ? null : reader.GetString(4)
                });
            return products;
        }

        public async Task<Product?> GetProductByIdAsync(int id)
        {
            using var connection = _dbConnectionFactory.CreateConnection();
            await connection.OpenAsync();

            var sql = "SELECT Id, Name, Description, Price, ImgUrl FROM Products WHERE Id = @Id";
            using var cmd = new SqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@Id", id);

            using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return new Product
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Description = reader.GetString(2),
                    Price = reader.GetDecimal(3),
                    ImgUrl = reader.IsDBNull(4) ? null : reader.GetString(4)
                };
            }
            return null;
        }

        public async Task<IEnumerable<Product>> GetProductsByIdsAsync(IEnumerable<int> ids)
        {
            var products = new List<Product>();

            if(ids.Count() == 0)
                return products;

            using var connection = _dbConnectionFactory.CreateConnection();
            await connection.OpenAsync();

            var sql = $"SELECT Id, Name, Description, Price, ImgUrl FROM Products WHERE Id IN ({string.Join(", ", ids)})";
            using var cmd = new SqlCommand(sql, connection);

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                products.Add(new Product
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Description = reader.GetString(2),
                    Price = reader.GetDecimal(3),
                    ImgUrl = reader.IsDBNull(4) ? null : reader.GetString(4)
                });
            }
            return products;
        }
    }
}

