using Newsletter.Features.Editions.Contracts;

namespace Newsletter.Features.Editions.Scheduling;

internal sealed class EditionStatus
{
    private readonly Lock _gate = new();
    private bool _isRunning;
    private DateTimeOffset? _nextScheduledAt;
    private DateTimeOffset? _lastFinishedAt;
    private EditionReportDto? _lastReport;

    public void Scheduled(DateTimeOffset? next)
    {
        lock (_gate)
        {
            _nextScheduledAt = next;
        }
    }

    public void Started()
    {
        lock (_gate)
        {
            _isRunning = true;
        }
    }

    public void Finished(EditionReportDto report, DateTimeOffset at)
    {
        lock (_gate)
        {
            _isRunning = false;
            _lastReport = report;
            _lastFinishedAt = at;
        }
    }

    public EditionStatusDto Snapshot(bool isQueued)
    {
        lock (_gate)
        {
            var state = _isRunning ? EditionState.Running : isQueued ? EditionState.Queued : EditionState.Idle;
            return new EditionStatusDto(state, _nextScheduledAt, _lastFinishedAt, _lastReport);
        }
    }
}
