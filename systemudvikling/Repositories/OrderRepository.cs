using System.Data;
using System.Data.Common;
using MySqlConnector;
using systemudvikling.Models;
using systemudvikling.Tools.game_match_api.tools;

namespace systemudvikling.Repositories
{
	public interface IOrderRepository
	{
		Task<List<Order>> GetOrderHistoryByUserID(int userId);
		Task<Order?> GetOrderByOrderId(int orderId);
		Task<List<Order>> GetAll();
		Task<int> CreateOrder(int userId, int statusId, int tableId, List<int> productIds);
		Task<List<Table>> GetAllTables();
		//Task CreateOrder(int userId, int statusId, int tableId, List<int> productIds);
		Task<List<OrderStatus>> GetAllOrderStatuses();
		Task UpdateStatus(int id, OrderStatus status);
	}

	public class OrderRepository : IOrderRepository
	{
		private readonly DbConnectionFactory _connectionFactory;

		public OrderRepository(DbConnectionFactory connectionFactory)
		{
			_connectionFactory = connectionFactory;
		}

		public async Task<Order?> GetOrderByOrderId(int orderId)
		{
			using MySqlConnection connection = _connectionFactory.CreateConnection();
			await connection.OpenAsync();

			using MySqlCommand command = connection.CreateCommand();
			command.CommandText = @"
				SELECT o.id AS order_id, o.user_id, o.paid, o.status_id, s.name AS status_name,
				       o.table_id, t.`number` AS table_number, t.is_outdoor AS table_is_outdoor, o.created_at, o.updated_at,
				       p.id AS product_id, p.name AS product_name, p.description AS product_description,
				       p.price AS product_price, p.product_category_id
				FROM orders AS o
				LEFT JOIN `tables` AS t ON t.id = o.table_id
				LEFT JOIN order_status AS s ON s.id = o.status_id
				LEFT JOIN order_products AS op ON op.order_id = o.id
				LEFT JOIN products AS p ON p.id = op.product_id
				WHERE o.id = @orderId;
			";

			MySqlParameter orderIdParameter = command.CreateParameter();
			orderIdParameter.ParameterName = "@orderId";
			orderIdParameter.Value = orderId;
			orderIdParameter.DbType = DbType.Int32;
			command.Parameters.Add(orderIdParameter);

			using MySqlDataReader reader = await command.ExecuteReaderAsync();
			int orderIdColumn = reader.GetOrdinal("order_id");
			Order? order = null;

			while (await reader.ReadAsync())
			{
				if (reader.GetInt32(orderIdColumn) != orderId)
				{
					return null;
				}

				if (order == null)
				{
					order = MapOrder(reader, orderId);
				}

				Product? product = MapProduct(reader);
				if (product != null)
				{
					order.Products.Add(product);
				}
			}

			return order;
		}

		private static Order MapOrder(DbDataReader reader, int orderId)
		{
			int userIdColumn = reader.GetOrdinal("user_id");
			int statusIdColumn = reader.GetOrdinal("status_id");
			int statusNameColumn = reader.GetOrdinal("status_name");
			int tableIdColumn = reader.GetOrdinal("table_id");
			int tableNumberColumn = reader.GetOrdinal("table_number");
			int tableIsOutdoorColumn = reader.GetOrdinal("table_is_outdoor");
			int createdAtColumn = reader.GetOrdinal("created_at");
			int updatedAtColumn = reader.GetOrdinal("updated_at");
			Order order = new Order();
			order.Id = orderId;
			order.Paid = reader.GetBoolean(reader.GetOrdinal("paid"));

			if (!reader.IsDBNull(userIdColumn))
			{
				order.UserId = reader.GetInt32(userIdColumn);
			}

			if (!reader.IsDBNull(statusIdColumn))
			{
				order.StatusId = reader.GetInt32(statusIdColumn);
			}

			if (!reader.IsDBNull(statusNameColumn))
			{
				order.StatusName = reader.GetString(statusNameColumn);
			}

			if (!reader.IsDBNull(tableIdColumn))
			{
				order.TableId = reader.GetInt32(tableIdColumn);
			}
			if (!reader.IsDBNull(tableNumberColumn))
			{
				order.TableNumber = reader.GetInt32(tableNumberColumn);
			}
			if (!reader.IsDBNull(tableIsOutdoorColumn))
			{
				order.TableIsOutdoor = reader.GetBoolean(tableIsOutdoorColumn);
			}
			order.CreatedAt = reader.GetDateTime(createdAtColumn);
			order.UpdatedAt = reader.GetDateTime(updatedAtColumn);

			return order;
		}

		private static Product? MapProduct(DbDataReader reader)
		{
			int productIdColumn = reader.GetOrdinal("product_id");
			if (reader.IsDBNull(productIdColumn))
			{
				return null;
			}

			int productNameColumn = reader.GetOrdinal("product_name");
			int productDescriptionColumn = reader.GetOrdinal("product_description");
			int productPriceColumn = reader.GetOrdinal("product_price");
			int productCategoryIdColumn = reader.GetOrdinal("product_category_id");
			Product product = new Product();
			product.Id = reader.GetInt32(productIdColumn);

			if (!reader.IsDBNull(productNameColumn))
			{
				product.Name = reader.GetString(productNameColumn);
			}
			if (!reader.IsDBNull(productDescriptionColumn))
			{
				product.Description = reader.GetString(productDescriptionColumn);
			}
			if (!reader.IsDBNull(productPriceColumn))
			{
				product.Price = reader.GetInt32(productPriceColumn);
			}
			if (!reader.IsDBNull(productCategoryIdColumn))
			{
				product.ProductCategoryId = reader.GetInt32(productCategoryIdColumn);
			}

			return product;
		}

		public async Task<List<Order>> GetOrderHistoryByUserID(int userId)
		{
			using MySqlConnection connection = _connectionFactory.CreateConnection();
			await connection.OpenAsync();

			using MySqlCommand command = connection.CreateCommand();
			command.CommandText = @"
				SELECT o.id AS order_id, o.user_id, o.paid, o.status_id, s.name AS status_name,
				       o.table_id, t.`number` AS table_number, t.is_outdoor AS table_is_outdoor, o.created_at, o.updated_at,
				       p.id AS product_id, p.name AS product_name, p.description AS product_description,
				       p.price AS product_price, p.product_category_id
				FROM orders AS o
				LEFT JOIN `tables` AS t ON t.id = o.table_id
				LEFT JOIN order_status AS s ON s.id = o.status_id
				LEFT JOIN order_products AS op ON op.order_id = o.id
				LEFT JOIN products AS p ON p.id = op.product_id
				WHERE o.user_id = @userId;
			";

			MySqlParameter userIdParameter = command.CreateParameter();
			userIdParameter.ParameterName = "@userId";
			userIdParameter.Value = userId;
			userIdParameter.DbType = DbType.Int32;
			command.Parameters.Add(userIdParameter);

			using MySqlDataReader reader = await command.ExecuteReaderAsync();
			return await ReadOrderHistory(reader);
		}

		private static async Task<List<Order>> ReadOrderHistory(DbDataReader reader)
		{
			int orderIdColumn = reader.GetOrdinal("order_id");
			List<Order> orders = new List<Order>();
			Order? currentOrder = null;

			while (await reader.ReadAsync())
			{
				int orderId = reader.GetInt32(orderIdColumn);
				if (currentOrder is null || currentOrder.Id != orderId)
				{
					currentOrder = MapOrder(reader, orderId);
					orders.Add(currentOrder);
				}

				Product? product = MapProduct(reader);
				if (product is not null)
				{
					currentOrder.Products.Add(product);
				}
			}

			return orders;
		}

		///<author>Lasse</author>
		public async Task<List<Order>> GetAll()
		{
			using MySqlConnection connection = _connectionFactory.CreateConnection();
			await connection.OpenAsync();

			using MySqlCommand command = connection.CreateCommand();
			command.CommandText = @"
				SELECT o.id AS order_id, o.user_id, o.paid, o.status_id, s.name AS status_name,
				       o.table_id, t.`number` AS table_number, t.is_outdoor AS table_is_outdoor, o.created_at, o.updated_at,
				       p.id AS product_id, p.name AS product_name, p.description AS product_description,
				       p.price AS product_price, p.product_category_id
				FROM orders AS o
				LEFT JOIN `tables` AS t ON t.id = o.table_id
				LEFT JOIN order_status AS s ON s.id = o.status_id
				LEFT JOIN order_products AS op ON op.order_id = o.id
				LEFT JOIN products AS p ON p.id = op.product_id
				ORDER BY o.id DESC, op.id ASC;
			";
			using MySqlDataReader reader = await command.ExecuteReaderAsync();
			return await ReadOrderHistory(reader);
		}
		///<author>Lasse</author>
		public async Task<List<OrderStatus>> GetAllOrderStatuses()
		{
			using MySqlConnection connection = _connectionFactory.CreateConnection();
			await connection.OpenAsync();

			using MySqlCommand command = connection.CreateCommand();
			command.CommandText = @"
			SELECT id, name 
			FROM order_status
			ORDER BY id
			";
			using MySqlDataReader reader = await command.ExecuteReaderAsync();
			List<OrderStatus> statuses = new List<OrderStatus>();
			while (await reader.ReadAsync())
			{
				OrderStatus status = new OrderStatus();
				status.Id = reader.GetInt32("id");
				status.Name = reader.GetString("name");
				statuses.Add(status);
			}

			return statuses;
		}

		///<author>Lasse</author>
		public async Task UpdateStatus(int id, OrderStatus status)
		{
			using MySqlConnection connection = _connectionFactory.CreateConnection();
			await connection.OpenAsync();

			using MySqlCommand command = connection.CreateCommand();
			command.CommandText = @"
			UPDATE orders
			SET status_id = @statusId
			WHERE id = @orderId;
			";
			command.Parameters.AddWithValue("@statusId", status.Id);
			command.Parameters.AddWithValue("@orderId", id);

			await command.ExecuteNonQueryAsync();
		}

		///<author>Lasse</author>
		public async Task<List<Table>> GetAllTables()
		{
			using MySqlConnection connection = _connectionFactory.CreateConnection();
			await connection.OpenAsync();

			using MySqlCommand command = connection.CreateCommand();
			command.CommandText = @"
			SELECT id, number
			FROM tables
			WHERE number IS NOT NULL
			ORDER BY number
			";

			using MySqlDataReader reader = await command.ExecuteReaderAsync();
			List<Table> tables = new List<Table>();
			while (await reader.ReadAsync())
			{
				Table table = new Table();
				table.Id = reader.GetInt32("id");
				table.Number = reader.GetInt32("number");
				tables.Add(table);
			}
			return tables;
		}

		public async Task<int> CreateOrder(int userId, int statusId, int tableId, List<int> productIds)
		{
			int[] orderProductIds = productIds.ToArray();
			if (orderProductIds.Length == 0)
			{
				throw new ArgumentException("Bestillingen skal indeholde mindst ét produkt.", nameof(productIds));
			}

			await using MySqlConnection connection = _connectionFactory.CreateConnection();
			await connection.OpenAsync();
			await using MySqlTransaction transaction = await connection.BeginTransactionAsync();

			using MySqlCommand orderCommand = connection.CreateCommand();
			orderCommand.Transaction = transaction;
			orderCommand.CommandText = @"
				INSERT INTO orders (user_id, status_id, table_id)
				VALUES (@userId, @statusId, @tableId);
			";
			orderCommand.Parameters.AddWithValue("@userId", userId);
			orderCommand.Parameters.AddWithValue("@statusId", statusId);
			orderCommand.Parameters.AddWithValue("@tableId", tableId);
			await orderCommand.ExecuteNonQueryAsync();

			int orderId = checked((int)orderCommand.LastInsertedId);
			using MySqlCommand productCommand = connection.CreateCommand();
			productCommand.Transaction = transaction;
			productCommand.CommandText = @"
				INSERT INTO order_products (order_id, product_id)
				VALUES (@orderId, @productId);
			";
			productCommand.Parameters.AddWithValue("@orderId", orderId);
			MySqlParameter productIdParameter = productCommand.Parameters.Add("@productId", MySqlDbType.Int32);

			foreach (int productId in orderProductIds)
			{
				productIdParameter.Value = productId;
				await productCommand.ExecuteNonQueryAsync();
			}

			Dictionary<int, int> productQuantities = orderProductIds
				.GroupBy(productId => productId)
				.ToDictionary(group => group.Key, group => group.Count());
			SortedDictionary<int, Dictionary<int, decimal>> recipeAmounts =
				await GetRecipeAmountsAsync(connection, transaction, orderId);
			Dictionary<int, decimal> stockRequirements =
				await CheckStockAsync(connection, transaction, recipeAmounts, productQuantities);
			await DeductStockAsync(connection, transaction, stockRequirements);

			await transaction.CommitAsync();
			return orderId;
		}


		private static async Task<SortedDictionary<int, Dictionary<int, decimal>>> GetRecipeAmountsAsync(
			MySqlConnection connection, MySqlTransaction transaction, int orderId)
		{
			SortedDictionary<int, Dictionary<int, decimal>> recipeAmounts = new();

			using MySqlCommand readCmd = connection.CreateCommand();
			readCmd.Transaction = transaction;
			readCmd.CommandText = @"
                SELECT i.id, pi.ingredient_amount, pi.product_id,
                    (pi.ingredient_unit_id IS NOT NULL AND
                        (i.unit_id IS NULL OR pi.ingredient_unit_id <> i.unit_id)) AS needs_conversion,
                    COALESCE(NULLIF(TRIM(recipe_unit.shorthand), ''), recipe_unit.name, ''),
                    COALESCE(NULLIF(TRIM(stock_unit.shorthand), ''), stock_unit.name, '')
                FROM product_ingredients AS pi
                LEFT JOIN ingredients AS i ON i.id = pi.ingredient_id
                LEFT JOIN ingredient_units AS recipe_unit ON recipe_unit.id = pi.ingredient_unit_id
                LEFT JOIN ingredient_units AS stock_unit ON stock_unit.id = i.unit_id
                WHERE EXISTS (
                    SELECT 1 FROM order_products AS op
                    WHERE op.order_id = @orderId AND op.product_id = pi.product_id
                );
                ";

			readCmd.Parameters.Add("@orderId", MySqlDbType.Int32).Value = orderId;

			await using MySqlDataReader reader = await readCmd.ExecuteReaderAsync();
			while (await reader.ReadAsync())
			{
				if (reader.IsDBNull(0) || reader.IsDBNull(1))
				{
					throw new InvalidOperationException();
				}

				int ingredientId = reader.GetInt32(0);
				decimal amount = Convert.ToDecimal(reader.GetValue(1));
				if (amount < 0)
				{
					throw new InvalidOperationException();
				}

				if (amount == 0)
				{
					continue;
				}

				if (reader.GetBoolean("needs_conversion"))
				{
					amount = ConvertToStockUnit(amount, reader.GetString(4), reader.GetString(5));
				}

				if (!recipeAmounts.TryGetValue(ingredientId, out Dictionary<int, decimal>? productAmounts))
				{
					productAmounts = new();
					recipeAmounts.Add(ingredientId, productAmounts);
				}

				int productId = reader.GetInt32(2);
				productAmounts[productId] = productAmounts.GetValueOrDefault(productId) + amount;
			}

			return recipeAmounts;
		}

		private static async Task<Dictionary<int, decimal>> CheckStockAsync(
			MySqlConnection connection, MySqlTransaction transaction,
			SortedDictionary<int, Dictionary<int, decimal>> recipeAmounts, Dictionary<int, int> productQuantities)
		{
			Dictionary<int, decimal> requirements = new();
			Dictionary<int, StockShortage> productShortages = new();
			HashSet<string> sharedIngredientNames = new();

			using MySqlCommand command = connection.CreateCommand();
			command.Transaction = transaction;
			command.CommandText = @"
                SELECT COALESCE(amount, 0), COALESCE(NULLIF(TRIM(name), ''), CONCAT('ingredient #', id))
                FROM ingredients
                WHERE id = @id
                FOR UPDATE;
                ";
			MySqlParameter idParameter = command.Parameters.Add("@id", MySqlDbType.Int32);

			foreach ((int ingredientId, Dictionary<int, decimal> productAmounts) in recipeAmounts)
			{
				idParameter.Value = ingredientId;
				await using MySqlDataReader reader = await command.ExecuteReaderAsync();
				if (!await reader.ReadAsync())
				{
					throw new InvalidOperationException();
				}

				decimal available = Math.Max(0m, Convert.ToDecimal(reader.GetValue(0)));
				decimal required = productAmounts.Sum(product => product.Value * productQuantities[product.Key]);
				if (required <= available)
				{
					requirements.Add(ingredientId, required);
					continue;
				}

				if (RecordStockShortages(productAmounts, productQuantities, available, productShortages))
				{
					sharedIngredientNames.Add(reader.GetString(1));
				}
			}

			if (productShortages.Count > 0)
			{
				throw new InsufficientStockException(productShortages, sharedIngredientNames);
			}

			return requirements;
		}

		private static bool RecordStockShortages(Dictionary<int, decimal> productAmounts,
			Dictionary<int, int> productQuantities, decimal available, Dictionary<int, StockShortage> productShortages)
		{
			List<int> productsThatFitIndividually = new();
			decimal combinedAmount = 0;

			foreach ((int productId, decimal amountPerItem) in productAmounts)
			{
				decimal requestedAmount = amountPerItem * productQuantities[productId];
				if (requestedAmount > available)
				{
					StockShortage shortage = amountPerItem > available ? StockShortage.SoldOut : StockShortage.SelectedQuantity;
					if (!productShortages.TryGetValue(productId, out StockShortage existingShortage) || shortage > existingShortage)
					{
						productShortages[productId] = shortage;
					}
				}
				else
				{
					productsThatFitIndividually.Add(productId);
					combinedAmount += requestedAmount;
				}
			}

			if (combinedAmount <= available)
			{
				return false;
			}

			foreach (int productId in productsThatFitIndividually)
			{
				productShortages.TryAdd(productId, StockShortage.SharedIngredient);
			}

			return true;
		}

		private static async Task DeductStockAsync(MySqlConnection connection, MySqlTransaction transaction,
			Dictionary<int, decimal> requirements)
		{
			using MySqlCommand stockCommand = connection.CreateCommand();
			stockCommand.Transaction = transaction;
			stockCommand.CommandText = @"
                UPDATE ingredients
                SET amount = amount - @amount
                WHERE id = @id AND amount >= @amount;
                ";
			MySqlParameter idParameter = stockCommand.Parameters.Add("@id", MySqlDbType.Int32);
			MySqlParameter amountParameter = stockCommand.Parameters.Add("@amount", MySqlDbType.Decimal);
			int? stockScale = null;

			foreach ((int ingredientId, decimal amount) in requirements)
			{
				if (amount != decimal.Truncate(amount))
				{
					if (!stockScale.HasValue)
					{
						using MySqlCommand scaleCommand = connection.CreateCommand();
						scaleCommand.Transaction = transaction;
						scaleCommand.CommandText = @"
                            SELECT NUMERIC_SCALE
                            FROM INFORMATION_SCHEMA.COLUMNS
                            WHERE TABLE_SCHEMA = DATABASE()
                                AND TABLE_NAME = 'ingredients'
                                AND COLUMN_NAME = 'amount';
                            ";
						stockScale = Math.Min(28, Convert.ToInt32(await scaleCommand.ExecuteScalarAsync()));
					}

					if (amount != decimal.Round(amount, stockScale.Value))
					{
						throw new InvalidOperationException();
					}
				}

				idParameter.Value = ingredientId;
				amountParameter.Value = amount;
				if (await stockCommand.ExecuteNonQueryAsync() != 1)
				{
					throw new InvalidOperationException();
				}
			}
		}

		private static decimal ConvertToStockUnit(decimal amount, string recipeUnit, string stockUnit)
		{
			(string Dimension, decimal Factor)? recipe = GetUnitFactor(recipeUnit);
			(string Dimension, decimal Factor)? stock = GetUnitFactor(stockUnit);
			if (!recipe.HasValue || !stock.HasValue || recipe.Value.Dimension != stock.Value.Dimension)
			{
				throw new InvalidOperationException();
			}

			return amount * recipe.Value.Factor / stock.Value.Factor;
		}

		private static (string Dimension, decimal Factor)? GetUnitFactor(string unit)
		{
			switch (unit.Trim().TrimEnd('.').ToLowerInvariant())
			{
				case "l":
				case "liter":
				case "litre":
					return ("volume", 1000m);
				case "dl":
				case "deciliter":
				case "decilitre":
					return ("volume", 100m);
				case "cl":
				case "centiliter":
				case "centilitre":
					return ("volume", 10m);
				case "ml":
				case "milliliter":
				case "millilitre":
					return ("volume", 1m);
				case "kg":
				case "kilogram":
					return ("mass", 1000000m);
				case "g":
				case "gram":
					return ("mass", 1000m);
				case "mg":
				case "milligram":
					return ("mass", 1m);
				case "stk":
				case "styk":
				case "stykker":
					return ("count", 1m);
				default:
					return null;
			}
		}
	}
}
