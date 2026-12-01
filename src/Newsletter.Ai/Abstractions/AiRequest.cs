namespace Newsletter.Ai.Abstractions;

public sealed record AiRequest(string Instructions, string Input, int MaxOutputTokens, float Temperature);
