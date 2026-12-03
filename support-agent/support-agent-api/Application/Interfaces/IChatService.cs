using support_agent_api.Application.DTO;

namespace support_agent_api.Application.Interfaces
{
    public interface IChatService
    {
        Task StreamReplyAsync(ChatRequest request, Stream output);
    }
}