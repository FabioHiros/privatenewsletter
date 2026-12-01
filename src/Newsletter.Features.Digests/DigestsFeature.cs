using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Newsletter.Features.Digests.Prompts;
using Newsletter.Features.Digests.Selection;
using Newsletter.Kernel.Modules;

namespace Newsletter.Features.Digests;

public sealed class DigestsFeature : IFeatureModule
{
    public void AddServices(IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<DigestsOptions>().BindConfiguration(DigestsOptions.SectionName);
        services.AddSingleton<OverviewPromptFactory>();
        services.AddScoped<StoryEditor>();
    }
}
