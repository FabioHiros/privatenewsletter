using Microsoft.Extensions.Options;
using Newsletter.Features.Assistant.Agent;
using Newsletter.Features.Assistant.Contracts;
using Newsletter.Features.Assistant.Domain;
using Newsletter.Features.Assistant.Storage;
using Newsletter.Kernel.Messaging;
using Newsletter.Kernel.Persistence;
using Newsletter.Kernel.Results;

namespace Newsletter.Features.Assistant.Slices.AskAssistant;

internal sealed class AskAssistantHandler(
    IRepository<ConversationTurn> turns,
    AssistantAgent agent,
    IOptions<AssistantOptions> options,
    TimeProvider time)
    : IHandler<AskAssistantCommand, string>
{
    public async Task<Result<string>> HandleAsync(AskAssistantCommand request, CancellationToken cancellationToken)
    {
        var settings = options.Value;
        var historyStart = time.GetUtcNow().AddHours(-settings.HistoryHours);
        var recent = await turns.ListAsync(new RecentTurns(request.ConversationId, historyStart, settings.HistoryTurns), cancellationToken);
        var question = Compose(request.Message, request.QuotedText, settings.QuotedTextLength);

        var answer = await agent.AnswerAsync(recent.Reverse(), question, cancellationToken);
        if (answer.IsFailure)
        {
            return answer.Error;
        }

        foreach (var expired in await turns.ListAsync(new ExpiredTurns(request.ConversationId, historyStart), cancellationToken))
        {
            turns.Remove(expired);
        }

        turns.Add(ConversationTurn.Create(request.ConversationId, question, answer.Value, time.GetUtcNow()));
        return answer.Value;
    }

    private static string Compose(string message, string? quotedText, int quotedTextLength)
    {
        if (string.IsNullOrWhiteSpace(quotedText))
        {
            return message.Trim();
        }

        var quote = quotedText.Length <= quotedTextLength ? quotedText : quotedText[..quotedTextLength] + "…";
        return $"(Replying to this earlier message:\n\"\"\"\n{quote.Trim()}\n\"\"\")\n\n{message.Trim()}";
    }
}
