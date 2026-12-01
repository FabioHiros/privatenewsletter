using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Newsletter.Features.Summaries.Prompts;
using Newsletter.Kernel.Modules;

namespace Newsletter.Features.Summaries;

public sealed class SummariesFeature : IFeatureModule
{
    public void AddServices(IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<SummariesOptions>().BindConfiguration(SummariesOptions.SectionName);
        services.AddSingleton<SummaryPromptFactory>();
    }
}
