using Newsletter.Features.Sources.Contracts;
using Newsletter.Features.Telegram.Bot;
using Newsletter.Features.Telegram.Domain;
using Newsletter.Features.Telegram.Formatting;
using Newsletter.Kernel.Messaging;

namespace Newsletter.Features.Telegram.Commands;

internal sealed class SourcesBotCommand(ISender sender) : IBotCommand
{
    public string Name => "sources";

    public string Description => "List the news sources being followed";

    public ChatAccess RequiredAccess => ChatAccess.Subscriber;

    public async Task<string> ExecuteAsync(BotRequest request, CancellationToken cancellationToken)
    {
        var sources = await sender.SendAsync(new ListSourcesQuery(EnabledOnly: true), cancellationToken);
        if (sources.IsFailure)
        {
            return sources.Error.Message;
        }

        var lines = sources.Value.Select(source => "• " + DigestHtml.Encode(source.Name));
        return "<b>Following</b>\n" + string.Join('\n', lines);
    }
}
