using System.Data;
using Microsoft.Data.SqlClient;

namespace E_Commerce_API.Data
{
    public class SqlDbConnectionFactory : ISqlDbConnectionFactory
    {

        private readonly string _connectionString;

        public SqlDbConnectionFactory(string connectionString)
        {
            _connectionString = connectionString;
        }

        public SqlConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }
    }
}
