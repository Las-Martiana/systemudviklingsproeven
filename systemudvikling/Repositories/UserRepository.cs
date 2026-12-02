using MySqlConnector;
using systemudvikling.Tools.game_match_api.tools;

namespace systemudvikling.Repositories
{
    public interface IUserRepository
    {
        Task<string?> GetTest();
    }

    public class UserRepository : IUserRepository
    {
        private readonly DbConnectionFactory _connectionFactory;

        public UserRepository(DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<string?> GetTest()
        {
            using MySqlConnection connection = _connectionFactory.CreateConnection();

            await connection.OpenAsync();

            using MySqlCommand command = connection.CreateCommand();

            command.CommandText = @"
				    SELECT * FROM users;
			    ";

            using MySqlDataReader reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return "djiodwoajdiodiw";
            }

            return null;
        }
    }
}
