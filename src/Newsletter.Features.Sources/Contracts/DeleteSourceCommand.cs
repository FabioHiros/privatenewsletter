using Newsletter.Kernel.Messaging;
using Newsletter.Kernel.Results;

namespace Newsletter.Features.Sources.Contracts;

public sealed record DeleteSourceCommand(Guid Id) : ICommand<Unit>;
