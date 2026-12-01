namespace Newsletter.Features.Telegram.Slices.CreateSubscriber;

public sealed class CreateSubscriberForm
{
    public long ChatId { get; set; }

    public string Name { get; set; } = string.Empty;

    public bool IsTrusted { get; set; } = true;
}
