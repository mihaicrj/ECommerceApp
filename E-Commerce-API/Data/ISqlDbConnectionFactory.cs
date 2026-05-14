using System.Data;
using Microsoft.Data.SqlClient;

namespace E_Commerce_API.Data
{
    public interface ISqlDbConnectionFactory
    {
        SqlConnection CreateConnection();
    }
}
