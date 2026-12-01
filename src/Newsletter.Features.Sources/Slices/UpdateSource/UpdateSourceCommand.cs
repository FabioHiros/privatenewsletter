using Newsletter.Kernel.Messaging;
using Newsletter.Kernel.Results;

namespace Newsletter.Features.Sources.Slices.UpdateSource;

internal sealed record UpdateSourceCommand(Guid Id, string Name, string FeedUrl, bool IsEnabled) : ICommand<Unit>;
