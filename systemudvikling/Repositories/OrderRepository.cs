using MySqlConnector;
using System.Data;
using System.Data.Common;
using systemudvikling.Models;
using systemudvikling.Tools.game_match_api.tools;

namespace systemudvikling.Repositories
{
	public interface IOrderRepository
	{
		Task<List<Order>> GetOrderHistoryByUserID(int userId);
		Task<List<Order>> GetAll();

	}

	public class OrderRepository : IOrderRepository
	{
		private readonly DbConnectionFactory _connectionFactory;

		public OrderRepository(DbConnectionFactory connectionFactory)
		{
			_connectionFactory = connectionFactory;
		}

		public async Task<List<Order>> GetOrderHistoryByUserID(int userId)
		{
			using MySqlConnection connection = _connectionFactory.CreateConnection();
			await connection.OpenAsync();

			using MySqlCommand command = connection.CreateCommand();
			command.CommandText = @"
				SELECT o.id AS order_id, o.user_id, o.paid, o.status_id, s.name AS status_name,
				       p.id AS product_id, p.name AS product_name, p.description AS product_description,
				       p.price AS product_price, p.product_category_id
				FROM orders AS o
				LEFT JOIN order_status AS s ON s.id = o.status_id
				LEFT JOIN order_products AS op ON op.order_id = o.id
				LEFT JOIN products AS p ON p.id = op.product_id
				WHERE o.user_id = @userId
				ORDER BY o.id DESC, op.id ASC;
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
			int userIdColumn = reader.GetOrdinal("user_id");
			int paidColumn = reader.GetOrdinal("paid");
			int statusIdColumn = reader.GetOrdinal("status_id");
			int statusNameColumn = reader.GetOrdinal("status_name");
			int productIdColumn = reader.GetOrdinal("product_id");
			int productNameColumn = reader.GetOrdinal("product_name");
			int productDescriptionColumn = reader.GetOrdinal("product_description");
			int productPriceColumn = reader.GetOrdinal("product_price");
			int productCategoryIdColumn = reader.GetOrdinal("product_category_id");

			List<Order> orders = new List<Order>();
			Order? currentOrder = null;
			while (await reader.ReadAsync())
			{
				int orderId = reader.GetInt32(orderIdColumn);
				if (currentOrder is null || currentOrder.Id != orderId)
				{
					currentOrder = new Order();
					currentOrder.Id = orderId;
					currentOrder.UserId = reader.GetInt32(userIdColumn);
					currentOrder.Paid = reader.GetBoolean(paidColumn);

					if (!reader.IsDBNull(statusIdColumn))
					{
						currentOrder.StatusId = reader.GetInt32(statusIdColumn);
					}
					if (!reader.IsDBNull(statusNameColumn))
					{
						currentOrder.StatusName = reader.GetString(statusNameColumn);
					}

					orders.Add(currentOrder);
				}

				if (reader.IsDBNull(productIdColumn))
				{
					continue;
				}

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

				currentOrder.Products.Add(product);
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
				       p.id AS product_id, p.name AS product_name, p.description AS product_description,
				       p.price AS product_price, p.product_category_id
				FROM orders AS o
				LEFT JOIN order_status AS s ON s.id = o.status_id
				LEFT JOIN order_products AS op ON op.order_id = o.id
				LEFT JOIN products AS p ON p.id = op.product_id
				ORDER BY o.id DESC, op.id ASC;
			";
			using MySqlDataReader reader = await command.ExecuteReaderAsync();
			return await ReadOrderHistory(reader);
		}
	}
}
