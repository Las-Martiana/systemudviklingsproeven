using MySqlConnector;
using systemudvikling.Models;
using systemudvikling.Tools.game_match_api.tools;

namespace systemudvikling.Repositories;


public interface IIngredientRepository
{
	Task<List<Ingredient>> GetAll();

}

public class IngredientRepository : IIngredientRepository
{
	private readonly DbConnectionFactory _connectionFactory;

	public IngredientRepository(DbConnectionFactory connectionFactory)
	{
		_connectionFactory = connectionFactory;
	}

	public async Task<List<Ingredient>> GetAll()
	{
		List<Ingredient> ingredients = new();

		using MySqlConnection connection = _connectionFactory.CreateConnection();
		await connection.OpenAsync();

		using MySqlCommand command = connection.CreateCommand();
		command.CommandText = @"
				SELECT id, name, amount, unit_id, contains_alcohol FROM ingredients;
		";

		using MySqlDataReader reader = await command.ExecuteReaderAsync();

		while (await reader.ReadAsync())
		{
			ingredients.Add(new Ingredient
			{
				Id = reader.GetInt32(0),
				Name = reader.GetString(1),
				Amount = reader.GetInt32(2),
				UnitId = reader.GetInt32(3),
				ContainsAlcohol = reader.GetBoolean(4)
			});
		}
		return ingredients;
	}
}
