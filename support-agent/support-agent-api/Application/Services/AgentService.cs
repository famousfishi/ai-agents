using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using support_agent_api.Application.Interfaces;
using support_agent_api.Application.Tools;

namespace support_agent_api.Application.Services
{
    public class AgentService : IAgentService
    {
        private readonly IAIProvider _aIProvider;
        private readonly OrderTools _orderTools;

        public AgentService(IAIProvider aIProvider, OrderTools orderTools)
        {
            _aIProvider = aIProvider;
            _orderTools = orderTools;
        }

        public AIAgent CreateAgent()
        {
            IChatClient chatClient = _aIProvider.GetChatClient();

            return new ChatClientAgent(chatClient,
                name: "SupportAgent",
                instructions: "You are a support agent for an e-commerce platform. Your task is to assist customers with their inquiries and provide relevant information about their orders. You have access to the following tools: OrderTools. Use these tools to retrieve order details and provide accurate responses to customer queries.",
                tools: [AIFunctionFactory.Create(_orderTools.GetOrderStatusAsync, name: "GetOrderStatus")]);
        }
    }
}