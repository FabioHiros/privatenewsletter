using Newsletter.Features.Telegram.Gateway;

namespace Newsletter.Tests.Telegram;

public sealed class TelegramMessageSplitterTests
{
    [Fact]
    public void Short_messages_stay_whole()
    {
        Assert.Equal(["<b>Hi</b>\n\nthere"], TelegramMessageSplitter.Split("<b>Hi</b>\n\nthere"));
    }

    [Fact]
    public void Long_messages_split_between_blocks_and_respect_the_limit()
    {
        var blocks = Enumerable.Range(0, 10).Select(index => new string((char)('a' + index), 30));
        var html = string.Join("\n\n", blocks);

        var chunks = TelegramMessageSplitter.Split(html, maxLength: 100);

        Assert.All(chunks, chunk => Assert.True(chunk.Length <= 100));
        Assert.Equal(html, string.Join("\n\n", chunks));
    }

    [Fact]
    public void A_single_oversized_block_is_cut_to_the_limit()
    {
        var chunks = TelegramMessageSplitter.Split(new string('x', 250), maxLength: 100);

        Assert.Equal(100, Assert.Single(chunks).Length);
    }
}
