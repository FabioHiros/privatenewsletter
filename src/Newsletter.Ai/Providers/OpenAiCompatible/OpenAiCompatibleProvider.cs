using System.ClientModel;
using Newsletter.Ai.Abstractions;
using Newsletter.Kernel.Results;
using OpenAI.Chat;

namespace Newsletter.Ai.Providers.OpenAiCompatible;

internal sealed class OpenAiCompatibleProvider(string name, string model, string? reasoningEffort, ChatClient client) : IAiProvider
{
    public string Name => name;

    public async Task<Result<AiCompletion>> CompleteAsync(AiRequest request, CancellationToken cancellationToken)
    {
        ChatMessage[] messages = [new SystemChatMessage(request.Instructions), new UserChatMessage(request.Input)];
        var reply = await SendAsync(messages, Options(request.MaxOutputTokens, request.Temperature), cancellationToken);
        if (reply.IsFailure)
        {
            return reply.Error;
        }

        return string.IsNullOrWhiteSpace(reply.Value.Text)
            ? Error.Failure("Ai.EmptyCompletion", $"'{name}' returned an empty completion.")
            : new AiCompletion(reply.Value.Text, name, model);
    }

    public Task<Result<AiReply>> ChatAsync(AiChat chat, CancellationToken cancellationToken)
    {
        var options = Options(chat.MaxOutputTokens, chat.Temperature);
        foreach (var tool in chat.Tools)
        {
            options.Tools.Add(tool.ToChatTool());
        }

        return SendAsync(chat.Messages.Select(message => message.ToChatMessage()), options, cancellationToken);
    }

    private ChatCompletionOptions Options(int maxOutputTokens, float temperature)
    {
        var options = new ChatCompletionOptions
        {
            MaxOutputTokenCount = maxOutputTokens,
            Temperature = temperature,
        };

        if (!string.IsNullOrWhiteSpace(reasoningEffort))
        {
            options.ReasoningEffortLevel = new ChatReasoningEffortLevel(reasoningEffort);
        }

        return options;
    }

    private async Task<Result<AiReply>> SendAsync(IEnumerable<ChatMessage> messages, ChatCompletionOptions options, CancellationToken cancellationToken)
    {
        try
        {
            ChatCompletion completion = await client.CompleteChatAsync(messages, options, cancellationToken);
            var text = string.Concat(completion.Content.Select(part => part.Text)).Trim();
            var toolCalls = completion.ToolCalls.Select(call => call.ToAiToolCall()).ToList();
            return new AiReply(text, toolCalls, name, model);
        }
        catch (ClientResultException exception)
        {
            return Error.Unavailable("Ai.ProviderError", $"'{name}' answered with HTTP {exception.Status}: {exception.Message}");
        }
        catch (HttpRequestException exception)
        {
            return Error.Unavailable("Ai.Unreachable", $"'{name}' could not be reached: {exception.Message}");
        }
    }
}
