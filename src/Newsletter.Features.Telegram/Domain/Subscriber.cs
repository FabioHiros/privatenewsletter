using Newsletter.Kernel.Persistence;

namespace Newsletter.Features.Telegram.Domain;

internal sealed class Subscriber : Entity
{
    private Subscriber()
    {
    }

    public long ChatId { get; private init; }

    public string Name { get; private set; } = string.Empty;

    public bool IsTrusted { get; private set; }

    public DateTimeOffset CreatedAt { get; private init; }

    public ChatAccess Access => IsTrusted ? ChatAccess.Trusted : ChatAccess.Subscriber;

    public static Subscriber Create(long chatId, string name, bool isTrusted, DateTimeOffset now) => new()
    {
        ChatId = chatId,
        Name = name.Trim(),
        IsTrusted = isTrusted,
        CreatedAt = now,
    };

    public void Rename(string name) => Name = name.Trim();

    public void ChangeTrust(bool isTrusted) => IsTrusted = isTrusted;
}
