using Newsletter.Kernel.Persistence;

namespace Newsletter.Features.Telegram.Domain;

internal sealed class Subscriber : Entity
{
    private Subscriber()
    {
    }

    public long ChatId { get; private init; }

    public string Name { get; private set; } = string.Empty;

    public DateTimeOffset CreatedAt { get; private init; }

    public static Subscriber Create(long chatId, string name, DateTimeOffset now) => new()
    {
        ChatId = chatId,
        Name = name.Trim(),
        CreatedAt = now,
    };

    public void Rename(string name) => Name = name.Trim();
}
