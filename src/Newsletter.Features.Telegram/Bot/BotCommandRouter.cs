using System.Text;
using Newsletter.Features.Telegram.Formatting;
using Newsletter.Features.Telegram.Slices.IsSubscribed;
using Newsletter.Kernel.Messaging;

namespace Newsletter.Features.Telegram.Bot;

internal sealed class BotCommandRouter(IEnumerable<IBotCommand> commands, ISender sender)
{
    public const string ConversationCommand = "ask";

    private readonly Dictionary<string, IBotCommand> _commands =
        commands.ToDictionary(command => command.Name, StringComparer.OrdinalIgnoreCase);

    public IReadOnlyCollection<IBotCommand> Commands => _commands.Values;

    public async Task<string> RouteAsync(BotMessage message, CancellationToken cancellationToken)
    {
        var (name, arguments) = Parse(message.Text);
        if (!_commands.TryGetValue(name, out var command))
        {
            return Help();
        }

        if (!command.AllowsStrangers && !await IsSubscribedAsync(message.ChatId, cancellationToken))
        {
            return $"This bot is private. Ask the owner to add chat id <code>{message.ChatId}</code> as a subscriber.";
        }

        var request = new BotRequest(message.ChatId, message.SenderName, arguments, message.QuotedText);
        return await command.ExecuteAsync(request, cancellationToken);
    }

    private async Task<bool> IsSubscribedAsync(long chatId, CancellationToken cancellationToken)
    {
        var result = await sender.SendAsync(new IsSubscribedQuery(chatId), cancellationToken);
        return result.IsSuccess && result.Value;
    }

    private string Help()
    {
        var help = new StringBuilder("<b>Commands</b>");
        foreach (var command in _commands.Values.OrderBy(command => command.Name, StringComparer.Ordinal))
        {
            help.Append("\n/").Append(command.Name).Append(" — ").Append(DigestHtml.Encode(command.Description));
        }

        if (_commands.ContainsKey(ConversationCommand))
        {
            help.Append("\n\nOr just write to me: ask about the news, reply to a digest to ask about a story, or ask me to follow a new website.");
        }

        return help.ToString();
    }

    private static (string Name, string Arguments) Parse(string text)
    {
        var trimmed = text.Trim();
        if (!trimmed.StartsWith('/'))
        {
            return (ConversationCommand, trimmed);
        }

        trimmed = trimmed[1..];
        var space = trimmed.IndexOf(' ', StringComparison.Ordinal);
        var head = space < 0 ? trimmed : trimmed[..space];
        var arguments = space < 0 ? string.Empty : trimmed[(space + 1)..].Trim();
        var at = head.IndexOf('@', StringComparison.Ordinal);
        return (at < 0 ? head : head[..at], arguments);
    }
}
