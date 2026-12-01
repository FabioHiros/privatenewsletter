using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Newsletter.Features.Digests.Contracts;
using Newsletter.Features.Editions.Contracts;
using Newsletter.Features.Editions.Slices.RunEdition;
using Newsletter.Kernel.Messaging;

namespace Newsletter.Features.Editions.Scheduling;

internal sealed partial class EditionSchedulerService(
    IServiceScopeFactory scopes,
    EditionSchedule schedule,
    EditionTrigger trigger,
    EditionStatus status,
    TimeProvider time,
    ILogger<EditionSchedulerService> logger)
    : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (await MissedEditionAsync(stoppingToken) is { } missed)
        {
            LogCatchingUp(logger, missed);
            await RunOnceAsync(stoppingToken);
        }

        while (!stoppingToken.IsCancellationRequested)
        {
            var next = schedule.NextAfter(time.GetUtcNow());
            status.Scheduled(next);
            await WaitForTurnAsync(next, stoppingToken);
            if (stoppingToken.IsCancellationRequested)
            {
                return;
            }

            await RunOnceAsync(stoppingToken);
        }
    }

    private async Task<DateTimeOffset?> MissedEditionAsync(CancellationToken stoppingToken)
    {
        if (schedule.MissedSlot(time.GetUtcNow()) is not { } slot)
        {
            return null;
        }

        await using var scope = scopes.CreateAsyncScope();
        var latest = await scope.ServiceProvider.GetRequiredService<ISender>().SendAsync(GetDigestQuery.Latest, stoppingToken);
        return latest.IsSuccess && latest.Value.CreatedAt >= slot ? null : slot;
    }

    private async Task WaitForTurnAsync(DateTimeOffset? next, CancellationToken stoppingToken)
    {
        using var wait = CancellationTokenSource.CreateLinkedTokenSource(stoppingToken);
        var waits = new List<Task> { trigger.WaitAsync(wait.Token) };
        if (next is { } due)
        {
            waits.Add(Task.Delay(Max(due - time.GetUtcNow(), TimeSpan.Zero), time, wait.Token));
        }

        await Task.WhenAny(waits);
        await wait.CancelAsync();
    }

    private async Task RunOnceAsync(CancellationToken stoppingToken)
    {
        status.Started();
        EditionReportDto report;
        try
        {
            await using var scope = scopes.CreateAsyncScope();
            var sender = scope.ServiceProvider.GetRequiredService<ISender>();
            var result = await sender.SendAsync(new RunEditionCommand(), stoppingToken);
            report = result.IsSuccess ? result.Value : new EditionReportDto(0, 0, null, [result.Error.Message]);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            LogRunCrashed(logger, exception);
            report = new EditionReportDto(0, 0, null, [exception.Message]);
        }

        status.Finished(report, time.GetUtcNow());
        LogRunFinished(logger, report.ArticlesAdded, report.Summarized, report.DigestId);
    }

    private static TimeSpan Max(TimeSpan left, TimeSpan right) => left > right ? left : right;

    [LoggerMessage(Level = LogLevel.Information, Message = "Edition finished: {Added} new articles, {Summarized} summaries, digest {DigestId}")]
    private static partial void LogRunFinished(ILogger logger, int added, int summarized, Guid? digestId);

    [LoggerMessage(Level = LogLevel.Warning, Message = "The edition scheduled for {Slot} was missed (the app was asleep or restarting); running it now")]
    private static partial void LogCatchingUp(ILogger logger, DateTimeOffset slot);

    [LoggerMessage(Level = LogLevel.Error, Message = "Edition run crashed")]
    private static partial void LogRunCrashed(ILogger logger, Exception exception);
}
