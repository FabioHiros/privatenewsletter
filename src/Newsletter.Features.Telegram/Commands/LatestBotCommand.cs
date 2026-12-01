using Newsletter.Features.Digests.Contracts;
using Newsletter.Features.Telegram.Bot;
using Newsletter.Features.Telegram.Domain;
using Newsletter.Features.Telegram.Formatting;
using Newsletter.Kernel.Messaging;

namespace Newsletter.Features.Telegram.Commands;

internal sealed class LatestBotCommand(ISender sender) : IBotCommand
{
    public string Name => "latest";

    public string Description => "Send the most recent digest";

    public ChatAccess RequiredAccess => ChatAccess.Stranger;

    public async Task<string> ExecuteAsync(BotRequest request, CancellationToken cancellationToken)
    {
        var digest = await sender.SendAsync(GetDigestQuery.Latest, cancellationToken);
        return digest.IsSuccess ? DigestHtml.Format(digest.Value) : DigestHtml.Encode(digest.Error.Message);
    }
}
