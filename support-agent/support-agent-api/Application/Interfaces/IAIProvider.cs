using Microsoft.Extensions.AI;

namespace support_agent_api.Application.Interfaces
{
    public interface IAIProvider
    {
        IChatClient GetChatClient();
    }
}
