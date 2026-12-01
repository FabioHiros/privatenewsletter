using Newsletter.Kernel.Messaging;

namespace Newsletter.Features.Sources.Contracts;

public sealed record CreateSourceCommand(string Name, string FeedUrl) : ICommand<Guid>;
