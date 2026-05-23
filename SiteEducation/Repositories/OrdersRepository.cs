using SiteEducation.Models;

namespace SiteEducation.Repositories
{
    public class OrdersRepository : IOrdersRepository
    {
        public readonly List<Order> _orders = [];
        public void Add(Order order)
        {
            order.Id = Guid.NewGuid();
            order.DateCreationTime = DateTime.Now;
            order.DeliveryUser.Id = Guid.NewGuid();
            _orders.Add(order);
           
        }
    }
}
