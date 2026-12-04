using MySqlConnector;
using systemudvikling.Models;
using systemudvikling.Tools.game_match_api.tools;

namespace systemudvikling.Repositories
{
    public interface IProductRepo
    {
        Task<List<Product>> GetAllProductsAsync();
    }
    public class ProductRepo : IProductRepo
    {
        private readonly DbConnectionFactory _connectionFactory;

        public ProductRepo(DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }
        public async Task<List<Product>> GetAllProductsAsync()
        {


            List<Product> products = new();

            await using MySqlConnection connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            const string sql = """
            SELECT id, name, description, price, product_category_id
            FROM products
            ORDER BY id;
            """;

            await using MySqlCommand command = new(sql, connection);
            await using MySqlDataReader reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                Product product = new Product
                {

                    Name = reader.GetString("name")

                };

                products.Add(product);
            }

            return products;
        }
    }
}
