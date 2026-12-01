using Newsletter.Kernel.Messaging;
using Newsletter.Kernel.Results;

namespace Newsletter.Features.Editions.Contracts;

public sealed record RequestEditionCommand : ICommand<Unit>;
