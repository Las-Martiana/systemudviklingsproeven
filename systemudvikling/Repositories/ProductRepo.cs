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
            SELECT p.id, p.name, p.description, p.price, p.product_category_id, p.image_url,
                   pc.name AS product_category_name,
                   i.id AS ingredient_id, i.name AS ingredient_name, i.contains_alcohol
            FROM products AS p
            LEFT JOIN product_categories AS pc ON pc.id = p.product_category_id
            LEFT JOIN product_ingredients AS pi ON pi.product_id = p.id
            LEFT JOIN ingredients AS i ON i.id = pi.ingredient_id
            ORDER BY p.id;
            """;

            await using MySqlCommand command = new(sql, connection);
            await using MySqlDataReader reader = await command.ExecuteReaderAsync();

            int categoryIdColumn = reader.GetOrdinal("product_category_id");
            int categoryNameColumn = reader.GetOrdinal("product_category_name");
            int imageUrlColumn = reader.GetOrdinal("image_url");
            int ingredientIdColumn = reader.GetOrdinal("ingredient_id");
            int ingredientNameColumn = reader.GetOrdinal("ingredient_name");
            int containsAlcoholColumn = reader.GetOrdinal("contains_alcohol");
            Product? product = null;
            while (await reader.ReadAsync())
            {
                int productId = reader.GetInt32("id");
                if (product == null || product.Id != productId)
                {
                    product = new Product
                    {
                        Id = productId,
                        Name = reader.GetString("name"),
                        Description = reader.GetString("description"),
                        Price = reader.GetInt32("price")
                    };
                    if (!reader.IsDBNull(categoryIdColumn))
                    {
                        product.ProductCategoryId = reader.GetInt32(categoryIdColumn);
                    }
                    if (!reader.IsDBNull(categoryNameColumn))
                    {
                        product.ProductCategoryName = reader.GetString(categoryNameColumn);
                    }
                    if (!reader.IsDBNull(imageUrlColumn))
                    {
                        product.ImageUrl = reader.GetString(imageUrlColumn);
                    }

                    products.Add(product);
                }

                if (!reader.IsDBNull(ingredientIdColumn))
                {
                    Product.ProductIngredient ingredient = new Product.ProductIngredient
                    {
                        Id = reader.GetInt32(ingredientIdColumn),
                        ContainsAlcohol = reader.GetBoolean(containsAlcoholColumn)
                    };
                    if (!reader.IsDBNull(ingredientNameColumn))
                    {
                        ingredient.Name = reader.GetString(ingredientNameColumn);
                    }
                    product.Ingredients.Add(ingredient);
                }
            }

            return products;
        }
    }
}
