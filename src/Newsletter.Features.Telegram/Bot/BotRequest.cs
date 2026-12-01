using System.Globalization;

namespace Newsletter.Features.Telegram.Bot;

internal sealed record BotRequest(long ChatId, string? SenderName, string Arguments, string? QuotedText = null)
{
    public string ConversationId => "telegram:" + ChatId.ToString(CultureInfo.InvariantCulture);
}
