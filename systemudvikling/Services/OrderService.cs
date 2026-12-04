using systemudvikling.Models;
using systemudvikling.Repositories;

namespace systemudvikling.Services
{
	public interface IOrderService
	{
		Task<List<Order>> GetOrderHistoryByUserID(int userId);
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
	}
}
