using Microsoft.Data.SqlClient;

namespace ProductApiAdo.Data
{
    public class DatabaseHelper
    {
        private readonly string _connectionString = 
            "Server=localhost;Database=ProductDb;Trusted_Connection=True;TrustServerCertificate=True;";
        public SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }
    }
}