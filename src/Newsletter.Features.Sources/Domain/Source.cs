using Newsletter.Kernel.Persistence;

namespace Newsletter.Features.Sources.Domain;

internal sealed class Source : Entity
{
    private Source()
    {
    }

    public string Name { get; private set; } = string.Empty;

    public string FeedUrl { get; private set; } = string.Empty;

    public bool IsEnabled { get; private set; }

    public DateTimeOffset CreatedAt { get; private init; }

    public static Source Create(string name, string feedUrl, DateTimeOffset now) => new()
    {
        Name = name.Trim(),
        FeedUrl = feedUrl.Trim(),
        IsEnabled = true,
        CreatedAt = now,
    };

    public void Update(string name, string feedUrl, bool isEnabled)
    {
        Name = name.Trim();
        FeedUrl = feedUrl.Trim();
        IsEnabled = isEnabled;
    }
}
