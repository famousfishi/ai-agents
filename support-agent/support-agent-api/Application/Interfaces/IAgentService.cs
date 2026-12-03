using Microsoft.Agents.AI;

namespace support_agent_api.Application.Interfaces
{
    public interface IAgentService
    {
        AIAgent CreateAgent();
    }
}