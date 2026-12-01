namespace Newsletter.Features.Digests;

internal sealed class DigestsOptions
{
    public const string SectionName = "Digests";

    public int FirstDigestLookbackHours { get; set; } = 24;

    public int StoriesPerDigest { get; set; } = 10;

    public int MaxStoriesPerSource { get; set; } = 3;

    public int CandidateLimit { get; set; } = 80;

    public int OverviewMaxWords { get; set; } = 120;
}
