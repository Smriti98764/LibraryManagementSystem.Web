using Microsoft.Data.SqlClient;
using System.Data;

namespace LibraryManagementSystem.Web.Data
{
    public class DbConnector
    {
        private readonly IConfiguration _configuration;
        private readonly string _connectionString;

        public DbConnector(IConfiguration configuration)
        {
            _configuration = configuration;
            _connectionString = _configuration.GetConnectionString("DefaultConnection");
        }

        public IDbConnection CreateConnection()
            => new SqlConnection(_connectionString);
    }
}
