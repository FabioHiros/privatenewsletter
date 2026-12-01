namespace Newsletter.Features.Editions.Scheduling;

internal sealed class EditionsOptions
{
    public const string SectionName = "Editions";

    public bool ScheduleEnabled { get; set; } = true;

    public List<string> Times { get; set; } = ["07:00", "19:00"];

    public int SummarizeLookbackHours { get; set; } = 36;
}
