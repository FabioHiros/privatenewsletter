namespace Newsletter.Ai.Abstractions;

public sealed record AiMessage(AiRole Role, string Text, IReadOnlyList<AiToolCall> ToolCalls, string? ToolCallId)
{
    public static AiMessage Instructions(string text) => new(AiRole.System, text, [], null);

    public static AiMessage User(string text) => new(AiRole.User, text, [], null);

    public static AiMessage Assistant(string text) => new(AiRole.Assistant, text, [], null);

    public static AiMessage AssistantCalling(string text, IReadOnlyList<AiToolCall> toolCalls) => new(AiRole.Assistant, text, toolCalls, null);

    public static AiMessage ToolResult(string toolCallId, string text) => new(AiRole.Tool, text, [], toolCallId);
}
