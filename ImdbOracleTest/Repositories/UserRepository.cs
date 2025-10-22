using ImdbOracleTest.models;
using Oracle.ManagedDataAccess.Client;

namespace ImdbOracleTest.Repositories
{
    public class UserRepository : BaseRepository
    {
        public UserRepository(IConfiguration configuration) : base(configuration) { }

        public async Task<User> GetByUsername(string username)
        {
            using var connection = GetConnection();
            await connection.OpenAsync();

            var cmd = connection.CreateCommand();
            cmd.CommandText = "SELECT * FROM EP_Users WHERE Username = :username";
            cmd.Parameters.Add(new OracleParameter("username", username));

            using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return new User
                {
                    Id = reader.GetInt32(0),
                    Username = reader.GetString(1),
                    PasswordHash = reader.GetString(2)
                };
            }

            return null;
        }

        public async Task AddUser(User user)
        {
            using var connection = GetConnection();
            await connection.OpenAsync();

            var cmd = connection.CreateCommand();
            cmd.CommandText = @"INSERT INTO EP_Users (Username, PasswordHash)
                            VALUES (:username, :pass)";
            cmd.Parameters.Add(new OracleParameter("username", user.Username));
            cmd.Parameters.Add(new OracleParameter("pass", user.PasswordHash));

            await cmd.ExecuteNonQueryAsync();
        }
        public async Task<User> GetById(int userId)
        {
            using var connection = GetConnection();
            await connection.OpenAsync();

            var cmd = connection.CreateCommand();
            cmd.CommandText = "SELECT * FROM Users WHERE UserId = :id";
            cmd.Parameters.Add(new OracleParameter("id", userId));

            using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return new User
                {
                    Id = reader.GetInt32(0),
                    Username = reader.GetString(1),
                    PasswordHash = reader.GetString(2)
                };
            }

            return null;
        }
    }
}
