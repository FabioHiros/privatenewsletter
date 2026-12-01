using Newsletter.Features.Editions.Scheduling;

namespace Newsletter.Tests.Editions;

public sealed class EditionScheduleTests
{
    private static readonly TimeZoneInfo SaoPaulo = TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo");
    private static readonly TimeOnly[] Twice = [new(7, 0), new(19, 0)];

    [Fact]
    public void Picks_the_next_slot_later_the_same_day()
    {
        var now = new DateTimeOffset(2026, 11, 30, 12, 0, 0, TimeSpan.FromHours(-3));

        var next = EditionSchedule.NextAfter(now, SaoPaulo, Twice);

        Assert.Equal(new DateTimeOffset(2026, 11, 30, 19, 0, 0, TimeSpan.FromHours(-3)), next);
    }

    [Fact]
    public void Rolls_over_to_the_first_slot_tomorrow()
    {
        var now = new DateTimeOffset(2026, 11, 30, 20, 0, 0, TimeSpan.FromHours(-3));

        var next = EditionSchedule.NextAfter(now, SaoPaulo, Twice);

        Assert.Equal(new DateTimeOffset(2026, 12, 1, 7, 0, 0, TimeSpan.FromHours(-3)), next);
    }

    [Fact]
    public void Works_in_the_configured_zone_even_when_now_is_utc()
    {
        var now = new DateTimeOffset(2026, 11, 30, 21, 30, 0, TimeSpan.Zero);

        var next = EditionSchedule.NextAfter(now, SaoPaulo, Twice);

        Assert.Equal(new DateTimeOffset(2026, 11, 30, 22, 0, 0, TimeSpan.Zero), next?.ToUniversalTime());
    }

    [Fact]
    public void A_slot_exactly_now_is_not_repeated()
    {
        var now = new DateTimeOffset(2026, 11, 30, 7, 0, 0, TimeSpan.FromHours(-3));

        var next = EditionSchedule.NextAfter(now, SaoPaulo, Twice);

        Assert.Equal(new DateTimeOffset(2026, 11, 30, 19, 0, 0, TimeSpan.FromHours(-3)), next);
    }

    [Fact]
    public void A_slot_that_passed_while_the_app_was_down_is_reported_within_the_window()
    {
        var now = new DateTimeOffset(2026, 12, 1, 9, 48, 0, TimeSpan.FromHours(-3));

        var missed = EditionSchedule.MissedSlot(now, SaoPaulo, Twice, TimeSpan.FromHours(3));

        Assert.Equal(new DateTimeOffset(2026, 12, 1, 7, 0, 0, TimeSpan.FromHours(-3)), missed);
    }

    [Fact]
    public void Old_slots_are_not_caught_up()
    {
        var now = new DateTimeOffset(2026, 12, 1, 12, 0, 0, TimeSpan.FromHours(-3));

        Assert.Null(EditionSchedule.MissedSlot(now, SaoPaulo, Twice, TimeSpan.FromHours(3)));
    }

    [Fact]
    public void Last_nights_slot_counts_just_after_midnight()
    {
        var now = new DateTimeOffset(2026, 12, 2, 0, 30, 0, TimeSpan.FromHours(-3));

        var missed = EditionSchedule.MissedSlot(now, SaoPaulo, [new TimeOnly(22, 0)], TimeSpan.FromHours(3));

        Assert.Equal(new DateTimeOffset(2026, 12, 1, 22, 0, 0, TimeSpan.FromHours(-3)), missed);
    }
}
