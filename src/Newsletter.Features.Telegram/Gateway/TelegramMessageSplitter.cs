using System.Text;

namespace Newsletter.Features.Telegram.Gateway;

internal static class TelegramMessageSplitter
{
    public const int MaxLength = 4096;
    private const string BlockSeparator = "\n\n";

    public static IReadOnlyList<string> Split(string html, int maxLength = MaxLength)
    {
        var chunks = new List<string>();
        var current = new StringBuilder();

        foreach (var block in html.Split(BlockSeparator, StringSplitOptions.RemoveEmptyEntries))
        {
            var separatorLength = current.Length == 0 ? 0 : BlockSeparator.Length;
            if (current.Length + separatorLength + block.Length > maxLength && current.Length > 0)
            {
                chunks.Add(current.ToString());
                current.Clear();
            }

            if (current.Length > 0)
            {
                current.Append(BlockSeparator);
            }

            current.Append(block.Length > maxLength ? block[..maxLength] : block);
        }

        if (current.Length > 0)
        {
            chunks.Add(current.ToString());
        }

        return chunks;
    }
}
