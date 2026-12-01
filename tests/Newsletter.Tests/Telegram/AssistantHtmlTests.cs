using Newsletter.Features.Telegram.Formatting;

namespace Newsletter.Tests.Telegram;

public sealed class AssistantHtmlTests
{
    [Fact]
    public void Markdown_from_the_model_becomes_safe_telegram_html()
    {
        var html = AssistantHtml.Format("**Rates** <held>\n- see [the story](https://example.com/a?b=1&c=2)");

        Assert.Equal("<b>Rates</b> &lt;held&gt;\n• see <a href=\"https://example.com/a?b=1&amp;c=2\">the story</a>", html);
    }
}
