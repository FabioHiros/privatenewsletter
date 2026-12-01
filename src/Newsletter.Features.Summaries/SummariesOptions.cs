namespace Newsletter.Features.Summaries;

internal sealed class SummariesOptions
{
    public const string SectionName = "Summaries";

    public int MaxWords { get; set; } = 80;
}
