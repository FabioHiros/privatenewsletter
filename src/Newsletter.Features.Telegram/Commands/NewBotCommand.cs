using Newsletter.Features.Assistant.Contracts;
using Newsletter.Features.Telegram.Bot;
using Newsletter.Kernel.Messaging;

namespace Newsletter.Features.Telegram.Commands;

internal sealed class NewBotCommand(ISender sender) : IBotCommand
{
    public string Name => "new";

    public string Description => "Start a new conversation with the assistant";

    public bool AllowsStrangers => false;

    public async Task<string> ExecuteAsync(BotRequest request, CancellationToken cancellationToken)
    {
        var cleared = await sender.SendAsync(new ClearConversationCommand(request.ConversationId), cancellationToken);
        return cleared.IsSuccess ? "Fresh start. What would you like to know?" : cleared.Error.Message;
    }
}
