using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Newsletter.Features.Telegram.Bot;
using Newsletter.Features.Telegram.Gateway;
using Newsletter.Kernel.Modules;
using Telegram.Bot;

namespace Newsletter.Features.Telegram;

public sealed class TelegramFeature : IFeatureModule
{
    public void AddServices(IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<TelegramOptions>().BindConfiguration(TelegramOptions.SectionName);
        var options = configuration.GetSection(TelegramOptions.SectionName).Get<TelegramOptions>() ?? new TelegramOptions();
        services.AddImplementationsOf<IBotCommand>(typeof(TelegramFeature).Assembly, ServiceLifetime.Scoped);

        if (string.IsNullOrWhiteSpace(options.BotToken))
        {
            services.AddSingleton<ITelegramGateway, DisabledTelegramGateway>();
            return;
        }

        services.AddHttpClient(TelegramGateway.HttpClientName)
            .AddTypedClient<ITelegramBotClient>(http => new TelegramBotClient(new TelegramBotClientOptions(options.BotToken), http));
        services.AddSingleton<ITelegramGateway, TelegramGateway>();
        services.AddScoped<BotCommandRouter>();
        services.AddSingleton<BotInbox>();
        services.AddSingleton<IBotMessageProcessor, BotMessageProcessor>();
        services.AddSingleton<TelegramUpdateHandler>();
        services.AddHostedService<BotWorkerService>();
        services.AddHostedService<TelegramPollingService>();
    }
}
