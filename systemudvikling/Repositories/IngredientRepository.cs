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

    public async Task<List<IngredientRecord>> GetAllAsync()
    {
        List<IngredientRecord> record = new();

        using MySqlConnection connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        using MySqlCommand command = connection.CreateCommand();
        command.CommandText = @"
            SELECT i.id, i.name, i.unit_id, i.contains_alcohol,
                NULLIF(CONCAT_WS(' / ', NULLIF(TRIM(u.name), ''), NULLIF(TRIM(u.shorthand), '')), '') AS unit_label
            FROM ingredients AS i
            LEFT JOIN ingredient_units AS u ON u.id = i.unit_id;
        ";

        using MySqlDataReader reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            int? unitId = null;
            if (!reader.IsDBNull(2))
            {
                unitId = reader.GetInt32(2);
            }

            string? unitLabel = null;
            if (!reader.IsDBNull(4))
            {
                unitLabel = reader.GetString(4);
            }

            record.Add(new IngredientRecord
            (
                Id: reader.GetInt32(0),
                Name: reader.GetString(1),
                UnitId: unitId,
                ContainsAlcohol: reader.GetBoolean(3),
                Store: this,
                UnitLabel: unitLabel
            ));
        }
        return record;
    }

    public async Task<decimal> GetStock(int ingredientId)
    {
        using MySqlConnection connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        using MySqlCommand command = connection.CreateCommand();
        command.CommandText = @"
            SELECT amount FROM ingredients WHERE id = @id;
        ";
        command.Parameters.AddWithValue("@id", ingredientId);

        object? result = await command.ExecuteScalarAsync();
        if (result is null || result is DBNull)
        {
            return 0m;
        }

        return Convert.ToDecimal(result);
    }
    public async Task<bool> Consume(int ingredientId, int amount)
    {
        using MySqlConnection connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        using MySqlCommand command = connection.CreateCommand();
        command.CommandText = @"
            UPDATE ingredients 
            SET amount = amount - @amount
            WHERE id = @id AND amount >= @amount;
        ";

        command.Parameters.AddWithValue("@id", ingredientId);
        command.Parameters.AddWithValue("@amount", amount);

        int rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }
}
