using systemudvikling.Models;
using systemudvikling.Repositories;

namespace systemudvikling.Services
{
	public interface IOrderService
	{
		Task<List<Order>> GetOrderHistoryByUserID(int userId);
		Task<Order?> GetOrderByOrderId(int orderId);
		Task<List<Order>> GetAll();
		Task<List<Table>> GetAllTables();
		Task<List<OrderStatus>> GetAllOrderStatuses();
		Task UpdateStatus(int id, OrderStatus status);
	}

	public class OrderService : IOrderService
	{
		private readonly IOrderRepository _orderRepository;

		public OrderService(IOrderRepository orderRepository)
		{
			_orderRepository = orderRepository;
		}

		public Task<List<Order>> GetOrderHistoryByUserID(int userId)
		{
			return _orderRepository.GetOrderHistoryByUserID(userId);
		}

		public Task<Order?> GetOrderByOrderId(int orderId)
		{
			return _orderRepository.GetOrderByOrderId(orderId);
		}

		public Task<List<Order>> GetAll()
		{
			return _orderRepository.GetAll();
		}

		public Task<List<Table>> GetAllTables()
		{
			return _orderRepository.GetAllTables();
		}

		///<author>Lasse</author>
		public Task<List<OrderStatus>> GetAllOrderStatuses()
		{
			return _orderRepository.GetAllOrderStatuses();
		}

		///<author>Lasse</author>
		public Task UpdateStatus(int id, OrderStatus status)
		{
			return _orderRepository.UpdateStatus(id, status);
		}
	}
}
