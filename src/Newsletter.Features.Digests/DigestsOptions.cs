namespace Newsletter.Features.Digests;

internal sealed class DigestsOptions
{
    public const string SectionName = "Digests";

    public int FirstDigestLookbackHours { get; set; } = 24;

    public int MaxItems { get; set; } = 30;

    public int OverviewMaxWords { get; set; } = 120;
}
