namespace Newsletter.Kernel.Startup;

public interface IStartupTask
{
    int Order { get; }

    Task RunAsync(CancellationToken cancellationToken);
}
