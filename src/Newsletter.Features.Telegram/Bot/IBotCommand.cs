namespace Newsletter.Features.Telegram.Bot;

internal interface IBotCommand
{
    string Name { get; }

    string Description { get; }

    bool AllowsStrangers { get; }

    Task<string> ExecuteAsync(BotRequest request, CancellationToken cancellationToken);
}
