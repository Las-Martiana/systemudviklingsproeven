using MySqlConnector;
using systemudvikling.Models;
using systemudvikling.Services;
using systemudvikling.Tools.game_match_api.tools;

namespace systemudvikling.Repositories;

public class IngredientRepository : IIngredientRepository, IStockStore
{
    private readonly DbConnectionFactory _connectionFactory;

    public IngredientRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<List<IngredientRecord>> GetAll()
    {
        List<IngredientRecord> record = new();

        using MySqlConnection connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        using MySqlCommand command = connection.CreateCommand();
        command.CommandText = @"
				SELECT id, name, amount, unit_id, contains_alcohol FROM ingredients;
		";

        using MySqlDataReader reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            record.Add(new IngredientRecord
            (
                Id: reader.GetInt32(0),
                Name: reader.GetString(1),
                UnitId: reader.GetInt32(3),
                ContainsAlcohol: reader.GetBoolean(4),
                Store: this
            ));
        }
        return record;
    }

    public Task<int> GetStock(int ingredientId)
    {
        throw new NotImplementedException();
    }
}
