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
				       o.table_id, t.`number` AS table_number, o.created_at, o.updated_at,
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
				       o.table_id, t.`number` AS table_number, o.created_at, o.updated_at,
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
				       o.table_id, t.`number` AS table_number, o.created_at, o.updated_at,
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
        ///<author>Lasse</author>
        //public Task CreateOrder(int userId, int statusId, int tableId, List<int> productIds)
        //{

        //}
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

            /// Anna start (Tjek for udsolgt)
            List<string> soldOut = new();

            using MySqlCommand readCmd = connection.CreateCommand();
            readCmd.Transaction = transaction;
            readCmd.CommandText = @"
					SELECT p.id, p.name, i.amount, pi.ingredient_amount
					FROM products p
					JOIN product_ingredients pi ON pi.product_id = p.id
					JOIN ingredients i ON i.id = pi.ingredient_id
                    WHERE p.id = @productId;
			";
            MySqlParameter productParam = readCmd.Parameters.Add("@productId", MySqlDbType.Int32);

            foreach (int productId in orderProductIds)
            {
                int count = 0;
                foreach (int id in orderProductIds)
                {
                    if (id == productId)
                    {
                        count++;
                    }
                }

                productParam.Value = productId;

                await using (MySqlDataReader reader = await readCmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        int pid = reader.GetInt32("id");
                        string name = reader.GetString("name");
                        int stock = reader.GetInt32("amount");
                        int needed = reader.GetInt32("ingredient_amount") * count;

                        if (orderProductIds.Contains(pid) && stock < needed && !soldOut.Contains(name))
                        {
                            soldOut.Add(name);
                        }
                    }
                }

            }

            if (soldOut.Count > 0)
            {
                throw new InvalidOperationException($"En eller flere af disse varer er udsolgt(e): {string.Join(", ", soldOut)}");
            }

            // Anna slut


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

            await transaction.CommitAsync();
            return orderId;
        }
    }
}
