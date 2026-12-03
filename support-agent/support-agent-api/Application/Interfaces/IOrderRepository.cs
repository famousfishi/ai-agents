using support_agent_api.Domain.Entities;

namespace support_agent_api.Application.Interfaces
{
    public interface IOrderRepository
    {
        Task<Order?> GetOrderByIdAsync(int orderId);
    }
}
