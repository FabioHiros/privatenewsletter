using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Newsletter.Kernel.Modules;

namespace Newsletter.Features.Sources;

public sealed class SourcesFeature : IFeatureModule
{
    public void AddServices(IServiceCollection services, IConfiguration configuration) =>
        services.AddOptions<SourcesOptions>().BindConfiguration(SourcesOptions.SectionName);
}
