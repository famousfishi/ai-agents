using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;
using OpenAI;
using support_agent_api.Application.Interfaces;

namespace support_agent_api.Infrastructure.AI
{
    public class OpenAIProvider : IAIProvider
    {
        private readonly OpenAISettings _settings;

        public OpenAIProvider(IOptions<OpenAISettings> options)
        {
            _settings = options.Value;
        }

        public IChatClient GetChatClient()
        {
            return new OpenAIClient(_settings.ApiKey).GetChatClient(_settings.Model).AsIChatClient();
        }
    }
}