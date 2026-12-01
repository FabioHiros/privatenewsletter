using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newsletter.Ai.Abstractions;
using Newsletter.Features.Assistant.Domain;
using Newsletter.Features.Assistant.Tools;
using Newsletter.Kernel.Results;

namespace Newsletter.Features.Assistant.Agent;

internal sealed partial class AssistantAgent(
    [FromKeyedServices(AiPurposes.Assistant)] IAiProvider ai,
    AssistantToolbox toolbox,
    AssistantInstructions instructions,
    IOptions<AssistantOptions> options,
    ILogger<AssistantAgent> logger)
{
    private const string NoAnswer = "Sorry, I couldn't come up with an answer. Could you rephrase that?";

    public async Task<Result<string>> AnswerAsync(IEnumerable<ConversationTurn> history, string question, CancellationToken cancellationToken)
    {
        var messages = new List<AiMessage> { AiMessage.Instructions(instructions.Build()) };
        foreach (var turn in history)
        {
            messages.Add(AiMessage.User(turn.Question));
            messages.Add(AiMessage.Assistant(turn.Answer));
        }

        messages.Add(AiMessage.User(question));

        for (var round = 0; round < options.Value.MaxToolRounds; round++)
        {
            var reply = await ai.ChatAsync(Chat(messages, toolbox.Definitions), cancellationToken);
            if (reply.IsFailure)
            {
                return reply.Error;
            }

            if (!reply.Value.WantsTools)
            {
                return Final(reply.Value.Text);
            }

            messages.Add(AiMessage.AssistantCalling(reply.Value.Text, reply.Value.ToolCalls));
            foreach (var call in reply.Value.ToolCalls)
            {
                LogToolCall(logger, call.Name, call.Arguments);
                messages.Add(AiMessage.ToolResult(call.Id, await toolbox.InvokeAsync(call, cancellationToken)));
            }
        }

        var last = await ai.ChatAsync(Chat(messages, []), cancellationToken);
        return last.Map(reply => Final(reply.Text));
    }

    private AiChat Chat(IReadOnlyList<AiMessage> messages, IReadOnlyList<AiToolDefinition> tools) =>
        new([.. messages], tools, options.Value.MaxOutputTokens, options.Value.Temperature);

    private static string Final(string text) => string.IsNullOrWhiteSpace(text) ? NoAnswer : text.Trim();

    [LoggerMessage(Level = LogLevel.Information, Message = "Assistant calls {Tool} with {Arguments}")]
    private static partial void LogToolCall(ILogger logger, string tool, string arguments);
}
