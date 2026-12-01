using Newsletter.Features.Telegram.Domain;

namespace Newsletter.Features.Telegram.Bot;

internal interface IBotCommand
{
    string Name { get; }

    string Description { get; }

    ChatAccess RequiredAccess { get; }

    Task<string> ExecuteAsync(BotRequest request, CancellationToken cancellationToken);
}
