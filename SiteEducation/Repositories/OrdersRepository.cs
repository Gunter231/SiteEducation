using SiteEducation.Models;

namespace SiteEducation.Repositories
{
    public class OrdersRepository : IOrdersRepository
    {
        public readonly List<Order> _orders = [];
        public void Add(Order order)
        {
            order.Id = order.Id;
            _orders.Add(order);
        }
    }
}
