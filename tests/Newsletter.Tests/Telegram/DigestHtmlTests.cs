using Newsletter.Features.Digests.Contracts;
using Newsletter.Features.Telegram.Formatting;

namespace Newsletter.Tests.Telegram;

public sealed class DigestHtmlTests
{
    [Fact]
    public void Untrusted_text_is_escaped_for_telegram_html()
    {
        var digest = new DigestDto(
            Guid.CreateVersion7(),
            "Edition <1>",
            "Cats & dogs",
            DateTimeOffset.UnixEpoch,
            [new DigestItemDto("Feed", "<script>", "https://example.com/?a=1&b=2", "x < y", DateTimeOffset.UnixEpoch)]);

        var html = DigestHtml.Format(digest);

        Assert.Contains("<b>Edition &lt;1&gt;</b>", html, StringComparison.Ordinal);
        Assert.Contains("<i>Cats &amp; dogs</i>", html, StringComparison.Ordinal);
        Assert.Contains("href=\"https://example.com/?a=1&amp;b=2\">&lt;script&gt;</a>", html, StringComparison.Ordinal);
        Assert.DoesNotContain("<script>", html, StringComparison.Ordinal);
    }
}
