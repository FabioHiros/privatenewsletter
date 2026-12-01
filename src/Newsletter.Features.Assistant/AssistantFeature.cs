using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Newsletter.Features.Assistant.Agent;
using Newsletter.Features.Assistant.Tools;
using Newsletter.Kernel.Modules;

namespace Newsletter.Features.Assistant;

public sealed class AssistantFeature : IFeatureModule
{
    public void AddServices(IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<AssistantOptions>().BindConfiguration(AssistantOptions.SectionName);
        services.AddImplementationsOf<IAssistantTool>(typeof(AssistantFeature).Assembly, ServiceLifetime.Scoped);
        services.AddScoped<AssistantToolbox>();
        services.AddScoped<AssistantAgent>();
        services.AddSingleton<AssistantInstructions>();
    }
}
