using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Newsletter.Kernel.Modules;

public interface IFeatureModule
{
    void AddServices(IServiceCollection services, IConfiguration configuration);
}
