using Newsletter.Features.Assistant.Contracts;
using Newsletter.Features.Telegram.Bot;
using Newsletter.Features.Telegram.Domain;
using Newsletter.Features.Telegram.Formatting;
using Newsletter.Kernel.Messaging;

namespace Newsletter.Features.Telegram.Commands;

internal sealed class AskBotCommand(ISender sender) : IBotCommand
{
    public string Name => BotCommandRouter.ConversationCommand;

    public string Description => "Ask the assistant anything (you can also just write without a command)";

    public ChatAccess RequiredAccess => ChatAccess.Trusted;

    public async Task<string> ExecuteAsync(BotRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Arguments))
        {
            return "Ask me something, for example: <i>what happened in tech today?</i> or <i>follow theguardian.com</i>";
        }

        var answer = await sender.SendAsync(
            new AskAssistantCommand(request.ConversationId, request.Arguments, request.QuotedText), cancellationToken);
        return answer.IsSuccess ? AssistantHtml.Format(answer.Value) : DigestHtml.Encode(answer.Error.Message);
    }
}
