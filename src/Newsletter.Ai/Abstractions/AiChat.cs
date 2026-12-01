namespace Newsletter.Ai.Abstractions;

public sealed record AiChat(IReadOnlyList<AiMessage> Messages, IReadOnlyList<AiToolDefinition> Tools, int MaxOutputTokens, float Temperature);
