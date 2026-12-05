using Microsoft.Data.SqlClient;
using System.Data;

namespace PWGestionePizzeria.Services
{
    public class DbService : IAsyncDisposable
    {
        private string _connString;
        private SqlConnection _conn;

        public DbService(IConfiguration cfg)
        {
            _connString = cfg.GetConnectionString("DefaultConnection")!;
        }

        public async ValueTask DisposeAsync()
        {
            if (_conn != null)
            {
                await _conn.DisposeAsync();
            }
        }

        public async Task<IDbConnection> GetConnection()
        {
            if (_conn == null)
            {
                _conn = new SqlConnection(_connString);
            }

            if (_conn.State != ConnectionState.Open)
            {
                await _conn.OpenAsync();
            }

            return _conn;
        }
    }
}
