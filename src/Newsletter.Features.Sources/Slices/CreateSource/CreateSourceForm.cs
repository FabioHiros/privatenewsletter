namespace Newsletter.Features.Sources.Slices.CreateSource;

public sealed class CreateSourceForm
{
    public string Name { get; set; } = string.Empty;

    public string FeedUrl { get; set; } = string.Empty;
}
