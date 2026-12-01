namespace Newsletter.Features.Telegram.Bot;

internal sealed record BotMessage(long ChatId, string? SenderName, string Text, string? QuotedText);
