using Microsoft.Agents.AI;
using support_agent_api.Application.DTO;
using support_agent_api.Application.Interfaces;
using System.Collections.Concurrent;

namespace support_agent_api.Application.Services
{
    public class ChatService : IChatService
    {
        private readonly AIAgent _agent;
        private readonly ConcurrentDictionary<string, AgentSession> _sessions = new();

        public ChatService(IAgentService agentService)
        {
            _agent = agentService.CreateAgent();
        }

        public async Task StreamReplyAsync(ChatRequest request, Stream output)
        {
            if(string.IsNullOrWhiteSpace(request.Message))
            {
                request.Message = "Hello";
            }

            AgentSession session = await GetOrCreateSessionAsync(request.SessionId);

            await foreach (AgentResponseUpdate responseUpdate in _agent.RunStreamingAsync(request.Message, session))
            {
                if (string.IsNullOrEmpty(responseUpdate.Text))
                {
                    continue;
                }

                byte[] responseBytes = System.Text.Encoding.UTF8.GetBytes(responseUpdate.Text);
                await output.WriteAsync(responseBytes);
                await output.FlushAsync();
            }
        }

        private async Task<AgentSession> GetOrCreateSessionAsync(string sessionId)
        {
            if (_sessions.TryGetValue(sessionId, out AgentSession? session))
            {
                return session;
            }

            session = await _agent.CreateSessionAsync();
            _sessions[sessionId] = session;
            return session;
        }
    }
}