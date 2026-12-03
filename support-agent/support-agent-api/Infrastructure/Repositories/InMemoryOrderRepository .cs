using support_agent_api.Application.Interfaces;
using support_agent_api.Domain.Entities;

namespace support_agent_api.Infrastructure.Repositories
{
    public class InMemoryOrderRepository : IOrderRepository
    {
        private readonly List<Order> _orders =
    [
        new Order { Id = 1234, Status = "Out for delivery, arrives tomorrow" },
        new Order { Id = 5678, Status = "Delivered on 1 December" },
        new Order { Id = 9012, Status = "Processing, ships in 2 days" },
    ];

        public Task<Order?> GetOrderByIdAsync(int orderId)
        {
            Order? order = _orders.FirstOrDefault(o => o.Id == orderId);
            return Task.FromResult(order);
        }
    }
}