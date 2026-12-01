using System.Globalization;
using Microsoft.Extensions.Options;
using Newsletter.Kernel.Editorial;

namespace Newsletter.Features.Editions.Scheduling;

internal sealed class EditionSchedule(IOptionsMonitor<EditionsOptions> options, IOptionsMonitor<EditorialOptions> editorial)
{
    public DateTimeOffset? NextAfter(DateTimeOffset now) =>
        Slots() is { } slots ? NextAfter(now, slots.Zone, slots.Times) : null;

    public DateTimeOffset? MissedSlot(DateTimeOffset now) =>
        Slots() is { } slots ? MissedSlot(now, slots.Zone, slots.Times, TimeSpan.FromHours(options.CurrentValue.CatchUpHours)) : null;

    public static DateTimeOffset? NextAfter(DateTimeOffset now, TimeZoneInfo zone, IReadOnlyList<TimeOnly> times) =>
        Candidates(now, zone, times, firstDay: 0).Where(candidate => candidate > now).Order().Cast<DateTimeOffset?>().FirstOrDefault();

    public static DateTimeOffset? MissedSlot(DateTimeOffset now, TimeZoneInfo zone, IReadOnlyList<TimeOnly> times, TimeSpan window) =>
        Candidates(now, zone, times, firstDay: -1)
            .Where(candidate => candidate <= now && now - candidate <= window)
            .Order()
            .Cast<DateTimeOffset?>()
            .LastOrDefault();

    private static IEnumerable<DateTimeOffset> Candidates(DateTimeOffset now, TimeZoneInfo zone, IReadOnlyList<TimeOnly> times, int firstDay)
    {
        var localToday = DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(now, zone).DateTime);
        return Enumerable.Range(firstDay, 2 - firstDay)
            .SelectMany(offset => times.Select(time => localToday.AddDays(offset).ToDateTime(time)))
            .Select(local => new DateTimeOffset(local, zone.GetUtcOffset(local)));
    }

    private (TimeZoneInfo Zone, IReadOnlyList<TimeOnly> Times)? Slots()
    {
        var settings = options.CurrentValue;
        if (!settings.ScheduleEnabled || settings.Times.Count == 0)
        {
            return null;
        }

        var zone = TimeZoneInfo.FindSystemTimeZoneById(editorial.CurrentValue.TimeZone);
        return (zone, [.. settings.Times.Select(time => TimeOnly.Parse(time, CultureInfo.InvariantCulture)).Distinct()]);
    }
}
