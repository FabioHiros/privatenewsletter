using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Newsletter.Features.Articles.Feeds;
using Newsletter.Features.Digests.Contracts;
using Newsletter.Features.Editions.Scheduling;
using Newsletter.Features.Editions.Slices.RunEdition;
using Newsletter.Features.Sources.Contracts;
using Newsletter.Kernel.Editorial;

namespace Newsletter.Tests.Integration;

public sealed class EditionCatchUpTests
{
    private static readonly TimeSpan SaoPaulo = TimeSpan.FromHours(-3);

    [Fact]
    public async Task Starting_after_a_missed_slot_runs_that_edition()
    {
        await using var host = await FeatureTestHost.StartAsync(services =>
        {
            services.PostConfigure<EditionsOptions>(options =>
            {
                options.ScheduleEnabled = true;
                options.Times = ["09:00", "19:00"];
                options.CatchUpHours = 3;
            });
            services.PostConfigure<EditorialOptions>(options => options.TimeZone = "America/Sao_Paulo");
        });
        await host.SendAsync(new CreateSourceCommand("Example", "https://example.com/feed.xml"));
        host.Clock.SetUtcNow(new DateTimeOffset(2026, 12, 1, 3, 13, 0, SaoPaulo));
        host.Feed.Items.Add(Item("Night story", host.Clock.GetUtcNow()));
        var night = (await host.SendAsync(new RunEditionCommand())).Value.DigestId;

        host.Clock.SetUtcNow(new DateTimeOffset(2026, 12, 1, 10, 5, 0, SaoPaulo));
        host.Feed.Items.Add(Item("Morning story", host.Clock.GetUtcNow().AddHours(-1)));
        var scheduler = host.Services.GetServices<IHostedService>().OfType<EditionSchedulerService>().Single();
        await scheduler.StartAsync(CancellationToken.None);

        var latest = await WaitForDigestAfterAsync(host, night);
        await scheduler.StopAsync(CancellationToken.None);

        Assert.NotEqual(night, latest);
    }

    private static async Task<Guid?> WaitForDigestAfterAsync(FeatureTestHost host, Guid? previous)
    {
        for (var attempt = 0; attempt < 50; attempt++)
        {
            var latest = await host.SendAsync(GetDigestQuery.Latest);
            if (latest.IsSuccess && latest.Value.Id != previous)
            {
                return latest.Value.Id;
            }

            await Task.Delay(TimeSpan.FromMilliseconds(100), TimeProvider.System, CancellationToken.None);
        }

        return previous;
    }

    private static FeedItem Item(string title, DateTimeOffset publishedAt) =>
        new(title, $"https://example.com/{Uri.EscapeDataString(title)}", $"{title} happened.", publishedAt, []);
}
