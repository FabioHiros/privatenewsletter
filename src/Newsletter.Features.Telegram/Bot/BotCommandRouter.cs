using System.Text;
using Newsletter.Features.Telegram.Domain;
using Newsletter.Features.Telegram.Formatting;
using Newsletter.Features.Telegram.Slices.GetChatAccess;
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
        var access = await AccessOfAsync(message.ChatId, cancellationToken);
        var (name, arguments) = Parse(message.Text);
        if (!_commands.TryGetValue(name, out var command))
        {
            return Help(access);
        }

        if (access < command.RequiredAccess)
        {
            return Refusal(command.RequiredAccess, access, message.ChatId);
        }

        var request = new BotRequest(message.ChatId, message.SenderName, arguments, message.QuotedText);
        return await command.ExecuteAsync(request, cancellationToken);
    }

    private static string Refusal(ChatAccess required, ChatAccess access, long chatId) => required switch
    {
        ChatAccess.Trusted when access == ChatAccess.Stranger =>
            $"Chatting with the assistant is limited to people the owner approves (your chat id is <code>{chatId}</code>). Meanwhile, send /subscribe to get the digest here.",
        ChatAccess.Trusted =>
            $"Chatting with the assistant is limited to people the owner approves. Ask them to approve chat id <code>{chatId}</code>.",
        _ => "Send /subscribe first to get the digest here.",
    };

    private async Task<ChatAccess> AccessOfAsync(long chatId, CancellationToken cancellationToken)
    {
        var result = await sender.SendAsync(new GetChatAccessQuery(chatId), cancellationToken);
        return result.IsSuccess ? result.Value : ChatAccess.Stranger;
    }

    private string Help(ChatAccess access)
    {
        var help = new StringBuilder("<b>Commands</b>");
        var available = _commands.Values
            .Where(command => command.RequiredAccess <= access)
            .OrderBy(command => command.Name, StringComparer.Ordinal);
        foreach (var command in available)
        {
            help.Append("\n/").Append(command.Name).Append(" — ").Append(DigestHtml.Encode(command.Description));
        }

        if (access == ChatAccess.Trusted && _commands.ContainsKey(ConversationCommand))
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
