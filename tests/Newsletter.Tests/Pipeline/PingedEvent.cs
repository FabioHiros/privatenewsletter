using Newsletter.Kernel.Events;

namespace Newsletter.Tests.Pipeline;

internal sealed record PingedEvent(string Message) : IIntegrationEvent;
