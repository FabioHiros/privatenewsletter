using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Newsletter.Features.Editions.Scheduling;
using Newsletter.Kernel.Modules;

namespace Newsletter.Features.Editions;

public sealed class EditionsFeature : IFeatureModule
{
    public void AddServices(IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<EditionsOptions>().BindConfiguration(EditionsOptions.SectionName);
        services.AddSingleton<EditionSchedule>();
        services.AddSingleton<EditionTrigger>();
        services.AddSingleton<EditionStatus>();
        services.AddHostedService<EditionSchedulerService>();
    }
}
