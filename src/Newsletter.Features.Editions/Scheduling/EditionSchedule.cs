using System.Globalization;
using Microsoft.Extensions.Options;
using Newsletter.Kernel.Editorial;

namespace Newsletter.Features.Editions.Scheduling;

internal sealed class EditionSchedule(IOptionsMonitor<EditionsOptions> options, IOptionsMonitor<EditorialOptions> editorial)
{
    public DateTimeOffset? NextAfter(DateTimeOffset now)
    {
        var settings = options.CurrentValue;
        if (!settings.ScheduleEnabled || settings.Times.Count == 0)
        {
            return null;
        }

        var zone = TimeZoneInfo.FindSystemTimeZoneById(editorial.CurrentValue.TimeZone);
        var times = settings.Times.Select(time => TimeOnly.Parse(time, CultureInfo.InvariantCulture)).ToList();
        return NextAfter(now, zone, times);
    }

    public static DateTimeOffset? NextAfter(DateTimeOffset now, TimeZoneInfo zone, IReadOnlyList<TimeOnly> times)
    {
        var localToday = DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(now, zone).DateTime);
        return Enumerable.Range(0, 2)
            .SelectMany(offset => times.Select(time => localToday.AddDays(offset).ToDateTime(time)))
            .Select(local => new DateTimeOffset(local, zone.GetUtcOffset(local)))
            .Where(candidate => candidate > now)
            .Order()
            .Cast<DateTimeOffset?>()
            .FirstOrDefault();
    }
}
