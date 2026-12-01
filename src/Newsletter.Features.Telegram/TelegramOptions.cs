namespace Newsletter.Features.Telegram;

internal sealed class TelegramOptions
{
    public const string SectionName = "Telegram";

    public string BotToken { get; set; } = string.Empty;

    public int MaxConcurrentMessages { get; set; } = 4;
}
