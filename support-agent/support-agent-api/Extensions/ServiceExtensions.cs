using support_agent_api.Application.Interfaces;
using support_agent_api.Application.Services;
using support_agent_api.Application.Tools;
using support_agent_api.Infrastructure.AI;
using support_agent_api.Infrastructure.Repositories;

namespace support_agent_api.Extensions
{
    public static class ServiceExtensions
    {
        public static void AddServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<OpenAISettings>(configuration.GetSection("OpenAI"));

            services.AddSingleton<IChatService, ChatService>();
            services.AddSingleton<IOrderRepository, InMemoryOrderRepository>();
            services.AddSingleton<OrderTools>();
            services.AddSingleton<IAIProvider, OpenAIProvider>();
            services.AddSingleton<IAgentService, AgentService>();

        }
    }
}
