using systemudvikling.Models;
using systemudvikling.Repositories;

namespace systemudvikling.Services
{
	public interface IOrderService
	{
		Task<List<Order>> GetOrderHistoryByUserID(int userId);
		Task<Order?> GetOrderByOrderId(int orderId);
		Task<List<Order>> GetAll();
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
	}
}
