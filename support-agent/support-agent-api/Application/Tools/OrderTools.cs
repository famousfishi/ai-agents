using support_agent_api.Application.Interfaces;
using support_agent_api.Domain.Entities;
using System.ComponentModel;

namespace support_agent_api.Application.Tools
{
    public class OrderTools
    {
        private readonly IOrderRepository _orderRepository;

        public OrderTools(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }

        [Description("Gets the delivery status of a customer's order.")]
        public async Task<string> GetOrderStatusAsync([Description("The order number, for example 1234")] int orderId)
        {
            Order? order = await _orderRepository.GetOrderByIdAsync(orderId);

            if (order == null)
            {
                return $"Order with ID {orderId} not found.";
            }

            return $"The status of order {orderId} is: {order.Status}.";
        }
    }
}