namespace Newsletter.Features.Sources;

internal sealed class SourcesOptions
{
    public const string SectionName = "Sources";

    public List<DefaultSource> Defaults { get; set; } = [];
}
