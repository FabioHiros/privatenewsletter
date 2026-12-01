namespace Newsletter.Features.Sources.Slices.UpdateSource;

public sealed class UpdateSourceForm
{
    public string Name { get; set; } = string.Empty;

    public string FeedUrl { get; set; } = string.Empty;

    public bool IsEnabled { get; set; }
}
