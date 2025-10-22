using Microsoft.Extensions.Configuration;
using Oracle.ManagedDataAccess.Client;

namespace ImdbOracleTest.Repositories
{
    public abstract class BaseRepository
    {
        protected readonly IConfiguration _config;
        protected BaseRepository(IConfiguration config)
        {
            _config = config;
        }

        protected OracleConnection GetConnection()
        {
            return new OracleConnection(_config.GetConnectionString("OracleDb"));
        }
    }
}
