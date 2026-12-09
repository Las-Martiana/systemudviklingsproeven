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
		    SELECT id, name, unit_id, contains_alcohol FROM ingredients;
		";

        using MySqlDataReader reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            record.Add(new IngredientRecord
            (
                Id: reader.GetInt32(0),
                Name: reader.GetString(1),
                UnitId: reader.GetInt32(2),
                ContainsAlcohol: reader.GetBoolean(3),
                Store: this
            ));
        }
        return record;
    }

    public async Task<int> GetStock(int ingredientId)
    {
        using MySqlConnection connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        using MySqlCommand command = connection.CreateCommand();
        command.CommandText = @"
            SELECT amount FROM ingredients WHERE id = @id;
        ";
        command.Parameters.AddWithValue("@id", ingredientId);

        object? result = await command.ExecuteScalarAsync();
        return Convert.ToInt32(result);
    }
    public async Task<bool> Consume(int ingredientId, int amount)
    {
        using MySqlConnection connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        using MySqlCommand command = connection.CreateCommand();
        command.CommandText = @"
            UPDATE ingredients 
            SET amount = amount - @amount
            WHERE id = @id AND amount >= @amountRequest;
        ";

        command.Parameters.AddWithValue("@id", ingredientId);
        command.Parameters.AddWithValue("@amountRequest", amount);

        int rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }
}
