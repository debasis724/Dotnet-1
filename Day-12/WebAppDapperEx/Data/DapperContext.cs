using Microsoft.Data.SqlClient;
using System.Data;

namespace WebAppDapperEx.Data
{
    public class DapperContext
    {
        private IConfiguration _configuration;
        private readonly string _connectionString;
        public DapperContext(IConfiguration configuration)
        {
            _configuration = configuration;
            _connectionString = _configuration.GetConnectionString("IPLConStr");
        }
        public IDbConnection CreateConnection() => new SqlConnection(_connectionString);
    }
}
