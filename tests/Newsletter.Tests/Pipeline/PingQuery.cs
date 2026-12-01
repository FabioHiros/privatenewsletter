using Newsletter.Kernel.Messaging;

namespace Newsletter.Tests.Pipeline;

internal sealed record PingQuery : IQuery<int>;
