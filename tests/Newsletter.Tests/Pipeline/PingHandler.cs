using Newsletter.Kernel.Events;
using Newsletter.Kernel.Messaging;
using Newsletter.Kernel.Results;

namespace Newsletter.Tests.Pipeline;

internal sealed class PingHandler(IEventCollector events, PipelineJournal journal) : IHandler<PingCommand, string>
{
    public const string FailingMessage = "fail";

    public Task<Result<string>> HandleAsync(PingCommand request, CancellationToken cancellationToken)
    {
        journal.Record("handler");
        events.Raise(new PingedEvent(request.Message));
        Result<string> result = request.Message == FailingMessage
            ? Error.Failure("Ping.Failed", "Asked to fail.")
            : $"pong: {request.Message}";
        return Task.FromResult(result);
    }
}
