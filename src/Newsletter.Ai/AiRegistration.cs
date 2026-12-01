using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Newsletter.Ai.Abstractions;
using Newsletter.Ai.Configuration;
using Newsletter.Ai.Providers.OpenAiCompatible;
using Newsletter.Ai.Selection;
using Newsletter.Kernel.Modules;

namespace Newsletter.Ai;

public static class AiRegistration
{
    public static IServiceCollection AddAi(this IServiceCollection services)
    {
        services.AddOptions<AiOptions>().BindConfiguration(AiOptions.SectionName);
        services.AddHttpClient(OpenAiCompatibleProviderCreator.HttpClientName, client => client.Timeout = Timeout.InfiniteTimeSpan);

        services.AddImplementationsOf<IAiProviderCreator>(typeof(AiRegistration).Assembly, ServiceLifetime.Singleton);
        services.AddSingleton<AiProviderFactory>();
        services.AddSingleton<AiStrategyCache>();
        services.AddSingleton<IAiProvider>(provider => Selector(provider, purpose: null));
        services.AddKeyedSingleton<IAiProvider>(KeyedService.AnyKey, (provider, purpose) => Selector(provider, purpose as string));
        return services;
    }

    private static AiProviderSelector Selector(IServiceProvider provider, string? purpose) =>
        new(provider.GetRequiredService<IOptionsMonitor<AiOptions>>(), provider.GetRequiredService<AiStrategyCache>(), purpose);
}
