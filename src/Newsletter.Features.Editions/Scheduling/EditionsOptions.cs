namespace Newsletter.Features.Editions.Scheduling;

internal sealed class EditionsOptions
{
    public const string SectionName = "Editions";

    public bool ScheduleEnabled { get; set; } = true;

    public List<string> Times { get; set; } = [];

    public int CatchUpHours { get; set; } = 3;

    public int SummarizeLookbackHours { get; set; } = 36;
}
