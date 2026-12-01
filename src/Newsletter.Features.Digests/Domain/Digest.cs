using Newsletter.Kernel.Persistence;

namespace Newsletter.Features.Digests.Domain;

internal sealed class Digest : Entity
{
    private readonly List<DigestItem> _items = [];

    private Digest()
    {
    }

    public string Title { get; private init; } = string.Empty;

    public string Overview { get; private init; } = string.Empty;

    public string Provider { get; private init; } = string.Empty;

    public DateTimeOffset CoveredFrom { get; private init; }

    public DateTimeOffset CreatedAt { get; private init; }

    public IReadOnlyList<DigestItem> Items => _items;

    public static Digest Create(string title, string overview, string provider, DateTimeOffset coveredFrom, DateTimeOffset now, IEnumerable<DigestItem> items)
    {
        var digest = new Digest
        {
            Title = title,
            Overview = overview,
            Provider = provider,
            CoveredFrom = coveredFrom,
            CreatedAt = now,
        };

        digest._items.AddRange(items);
        return digest;
    }
}
