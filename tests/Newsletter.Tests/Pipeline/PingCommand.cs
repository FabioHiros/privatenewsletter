using Newsletter.Kernel.Messaging;

namespace Newsletter.Tests.Pipeline;

internal sealed record PingCommand(string Message) : ICommand<string>;
