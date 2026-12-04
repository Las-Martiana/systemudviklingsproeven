using MySqlConnector;
using systemudvikling.Models;
using systemudvikling.Tools.game_match_api.tools;

namespace systemudvikling.Repositories
{
	public interface IUserRepository
	{
		Task<UserDto?> GetUserByUsername(string username);
		Task<UserDto?> GetUserById(int id);
		Task<bool> CreateUser(string username, string passwordHash, int roleId);
		Task UpdateUser(User user);
		Task UpdatePassword(int id, string passwordHash);
		Task DeleteUserById(int id);
	}

	public class UserRepository : IUserRepository
	{
		private readonly DbConnectionFactory _connectionFactory;

		public UserRepository(DbConnectionFactory connectionFactory)
		{
			_connectionFactory = connectionFactory;
		}

		public async Task<UserDto?> GetUserByUsername(string username)
		{
			using MySqlConnection connection = _connectionFactory.CreateConnection();
			await connection.OpenAsync();

			using MySqlCommand command = connection.CreateCommand();
			command.CommandText = @"
				SELECT u.id, u.username, u.hashed_password, u.role_id, r.name AS role_name
				FROM users AS u
				LEFT JOIN user_roles AS r ON r.id = u.role_id
				WHERE u.username = @username
				LIMIT 2;
			";
			command.Parameters.AddWithValue("@username", username);

			using MySqlDataReader reader = await command.ExecuteReaderAsync();
			if (!await reader.ReadAsync())
			{
				return null;
			}

			UserDto userDto = ReadUserDto(reader);
			if (await reader.ReadAsync())
			{
				return null;
			}

			return userDto;
		}

		public async Task<UserDto?> GetUserById(int id)
		{
			using MySqlConnection connection = _connectionFactory.CreateConnection();
			await connection.OpenAsync();

			using MySqlCommand command = connection.CreateCommand();
			command.CommandText = @"
				SELECT u.id, u.username, u.hashed_password, u.role_id, r.name AS role_name
				FROM users AS u
				LEFT JOIN user_roles AS r ON r.id = u.role_id
				WHERE u.id = @id;
			";

			MySqlParameter idParameter = command.CreateParameter();
			idParameter.ParameterName = "@id";
			idParameter.Value = id;
			idParameter.DbType = System.Data.DbType.Int32;
			command.Parameters.Add(idParameter);

			using MySqlDataReader reader = await command.ExecuteReaderAsync();
			if (await reader.ReadAsync())
			{
				return ReadUserDto(reader);
			}

			return null;
		}

		public async Task<bool> CreateUser(string username, string passwordHash, int roleId)
		{
			using MySqlConnection connection = _connectionFactory.CreateConnection();
			await connection.OpenAsync();

			using MySqlCommand command = connection.CreateCommand();
			command.CommandText = @"
				INSERT INTO users (username, hashed_password, role_id)
				SELECT @username, @passwordHash, r.id
				FROM user_roles AS r
				LEFT JOIN users AS existing ON existing.username = @username
				WHERE r.id = @roleId AND existing.id IS NULL;
			";
			command.Parameters.AddWithValue("@username", username);
			command.Parameters.AddWithValue("@passwordHash", passwordHash);

			MySqlParameter roleIdParameter = command.CreateParameter();
			roleIdParameter.ParameterName = "@roleId";
			roleIdParameter.Value = roleId;
			roleIdParameter.DbType = System.Data.DbType.Int32;
			command.Parameters.Add(roleIdParameter);

			int affectedRows = await command.ExecuteNonQueryAsync();
			return affectedRows == 1;
		}

		public async Task UpdateUser(User user)
		{
			using MySqlConnection connection = _connectionFactory.CreateConnection();
			await connection.OpenAsync();

			using MySqlCommand command = connection.CreateCommand();
			command.CommandText = @"
				UPDATE users
				SET username = @username, role_id = @roleId
				WHERE id = @id;
			";
			command.Parameters.AddWithValue("@id", user.Id);
			command.Parameters.AddWithValue("@username", user.Username);

			MySqlParameter roleIdParameter = command.CreateParameter();
			roleIdParameter.ParameterName = "@roleId";
			roleIdParameter.Value = DBNull.Value;
			roleIdParameter.DbType = System.Data.DbType.Int32;
			if (user.RoleId.HasValue)
			{
				roleIdParameter.Value = user.RoleId.Value;
			}

			command.Parameters.Add(roleIdParameter);

			await command.ExecuteNonQueryAsync();
		}

		public async Task DeleteUserById(int id)
		{
			using MySqlConnection connection = _connectionFactory.CreateConnection();
			await connection.OpenAsync();

			using MySqlCommand command = connection.CreateCommand();
			command.CommandText = @"
				DELETE FROM users WHERE id = @id;
			";
			command.Parameters.AddWithValue("@id", id);

			await command.ExecuteNonQueryAsync();
		}

		public async Task UpdatePassword(int userId, string passwordHash)
		{
			using MySqlConnection connection = _connectionFactory.CreateConnection();
			await connection.OpenAsync();

			using MySqlCommand command = connection.CreateCommand();
			command.CommandText = @"
				UPDATE users
				SET hashed_password = @passwordHash
				WHERE id = @userId;
			";
			command.Parameters.AddWithValue("@userId", userId);
			command.Parameters.AddWithValue("@passwordHash", passwordHash);

			await command.ExecuteNonQueryAsync();
		}

		private static UserDto ReadUserDto(MySqlDataReader reader)
		{
			int id = reader.GetInt32(reader.GetOrdinal("id"));
			int usernameColumn = reader.GetOrdinal("username");
			int passwordHashColumn = reader.GetOrdinal("hashed_password");
			int roleIdColumn = reader.GetOrdinal("role_id");
			int roleNameColumn = reader.GetOrdinal("role_name");

			string username = string.Empty;
			if (!reader.IsDBNull(usernameColumn))
			{
				username = reader.GetString(usernameColumn);
			}

			string? passwordHash = null;
			if (!reader.IsDBNull(passwordHashColumn))
			{
				passwordHash = reader.GetString(passwordHashColumn);
			}

			int? roleId = null;
			if (!reader.IsDBNull(roleIdColumn))
			{
				roleId = reader.GetInt32(roleIdColumn);
			}

			string? roleName = null;
			if (!reader.IsDBNull(roleNameColumn))
			{
				roleName = reader.GetString(roleNameColumn);
			}

			return new UserDto(id, username, passwordHash, roleId, roleName);
		}
	}
}
