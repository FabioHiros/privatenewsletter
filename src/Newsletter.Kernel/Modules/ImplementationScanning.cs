using System.Reflection;
using Microsoft.Extensions.DependencyInjection;

namespace Newsletter.Kernel.Modules;

public static class ImplementationScanning
{
    public static IServiceCollection AddImplementationsOf<TService>(this IServiceCollection services, Assembly assembly, ServiceLifetime lifetime)
        where TService : class
    {
        var implementations = assembly.GetTypes()
            .Where(type => type is { IsClass: true, IsAbstract: false } && typeof(TService).IsAssignableFrom(type));

        foreach (var implementation in implementations)
        {
            services.Add(new ServiceDescriptor(typeof(TService), implementation, lifetime));
        }

        return services;
    }
}
