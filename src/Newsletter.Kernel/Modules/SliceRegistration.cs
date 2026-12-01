using System.Reflection;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Newsletter.Kernel.Events;
using Newsletter.Kernel.Messaging;
using Newsletter.Kernel.Messaging.Pipeline;
using Newsletter.Kernel.Startup;

namespace Newsletter.Kernel.Modules;

public static class SliceRegistration
{
    public static IServiceCollection AddSlices(this IServiceCollection services, Assembly assembly)
    {
        var types = assembly.GetTypes().Where(type => type is { IsClass: true, IsAbstract: false, IsGenericTypeDefinition: false }).ToList();

        foreach (var type in types)
        {
            foreach (var handlerInterface in ClosedInterfaces(type, typeof(IHandler<,>)))
            {
                services.AddScoped(type);
                services.AddScoped(handlerInterface, provider =>
                    HandlerPipeline.Create(provider, handlerInterface, provider.GetRequiredService(type)));
            }

            foreach (var eventInterface in ClosedInterfaces(type, typeof(IEventConsumer<>)))
            {
                services.AddScoped(eventInterface, type);
            }

            if (typeof(IStartupTask).IsAssignableFrom(type))
            {
                services.AddScoped(typeof(IStartupTask), type);
            }
        }

        services.AddValidatorsFromAssembly(assembly, ServiceLifetime.Scoped, includeInternalTypes: true);
        return services;
    }

    private static IEnumerable<Type> ClosedInterfaces(Type type, Type openInterface) =>
        type.GetInterfaces().Where(candidate => candidate.IsGenericType && candidate.GetGenericTypeDefinition() == openInterface);
}
