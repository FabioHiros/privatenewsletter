using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newsletter.Features.Sources.Contracts;
using Newsletter.Features.Sources.Domain;
using Newsletter.Features.Sources.Storage;
using Newsletter.Kernel.Messaging;
using Newsletter.Kernel.Persistence;
using Newsletter.Kernel.Startup;

namespace Newsletter.Features.Sources.Slices.SeedSources;

internal sealed partial class SeedDefaultSourcesTask(
    IRepository<Source> sources,
    ISender sender,
    IOptions<SourcesOptions> options,
    ILogger<SeedDefaultSourcesTask> logger)
    : IStartupTask
{
    public int Order => 100;

    public async Task RunAsync(CancellationToken cancellationToken)
    {
        if (await sources.AnyAsync(new AnySource(), cancellationToken))
        {
            return;
        }

        foreach (var source in options.Value.Defaults)
        {
            await sender.SendAsync(new CreateSourceCommand(source.Name, source.FeedUrl), cancellationToken);
        }

        LogSeeded(logger, options.Value.Defaults.Count);
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Seeded {Count} default sources")]
    private static partial void LogSeeded(ILogger logger, int count);
}
