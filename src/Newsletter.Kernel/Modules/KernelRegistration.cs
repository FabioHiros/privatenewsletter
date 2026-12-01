using Microsoft.Extensions.DependencyInjection;
using Newsletter.Kernel.Editorial;
using Newsletter.Kernel.Events;
using Newsletter.Kernel.Messaging;
using Newsletter.Kernel.Startup;

namespace Newsletter.Kernel.Modules;

public static class KernelRegistration
{
    public static IServiceCollection AddKernel(this IServiceCollection services)
    {
        services.AddSingleton(TimeProvider.System);
        services.AddOptions<EditorialOptions>().BindConfiguration(EditorialOptions.SectionName);
        services.AddScoped<IEventCollector, EventCollector>();
        services.AddScoped<IEventPublisher, InProcessEventPublisher>();
        services.AddScoped<ISender, Sender>();
        services.AddHostedService<StartupTaskRunner>();
        return services;
    }
}
