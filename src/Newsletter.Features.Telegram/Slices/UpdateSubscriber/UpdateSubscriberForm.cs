namespace Newsletter.Features.Telegram.Slices.UpdateSubscriber;

public sealed class UpdateSubscriberForm
{
    public string Name { get; set; } = string.Empty;

    public bool IsTrusted { get; set; }
}
