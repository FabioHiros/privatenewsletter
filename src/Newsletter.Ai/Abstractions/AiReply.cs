namespace Newsletter.Ai.Abstractions;

public sealed record AiReply(string Text, IReadOnlyList<AiToolCall> ToolCalls, string Provider, string Model)
{
    public bool WantsTools => ToolCalls.Count > 0;
}
