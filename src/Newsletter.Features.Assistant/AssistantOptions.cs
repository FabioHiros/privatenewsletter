namespace Newsletter.Features.Assistant;

internal sealed class AssistantOptions
{
    public const string SectionName = "Assistant";

    public int HistoryTurns { get; set; } = 6;

    public int HistoryHours { get; set; } = 24;

    public int MaxToolRounds { get; set; } = 6;

    public int MaxOutputTokens { get; set; } = 900;

    public float Temperature { get; set; } = 0.3f;

    public int QuotedTextLength { get; set; } = 1500;
}
