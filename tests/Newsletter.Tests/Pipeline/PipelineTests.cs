using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Newsletter.Kernel.Messaging;
using Newsletter.Kernel.Modules;
using Newsletter.Kernel.Persistence;
using Newsletter.Kernel.Results;
using NSubstitute;

namespace Newsletter.Tests.Pipeline;

public sealed class PipelineTests : IAsyncDisposable
{
    private readonly PipelineJournal _journal = new();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly ServiceProvider _services;

    public PipelineTests()
    {
        _unitOfWork.SaveChangesAsync(Arg.Any<CancellationToken>()).Returns(Task.CompletedTask).AndDoes(_ => _journal.Record("save"));

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton<IConfiguration>(new ConfigurationBuilder().Build());
        services.AddKernel();
        services.AddSingleton(_journal);
        services.AddSingleton(_unitOfWork);
        services.AddSlices(typeof(PipelineTests).Assembly);
        _services = services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true });
    }

    [Fact]
    public async Task Invalid_requests_are_rejected_before_the_handler_runs()
    {
        var result = await SendAsync(new PingCommand(string.Empty));

        Assert.Equal(ErrorKind.Validation, result.Error?.Kind);
        Assert.Empty(_journal.Entries);
    }

    [Fact]
    public async Task Successful_commands_are_saved_before_their_events_are_published()
    {
        var result = await SendAsync(new PingCommand("hello"));

        Assert.Equal("pong: hello", result.Value);
        Assert.Equal(["handler", "save", "event:hello"], _journal.Entries);
    }

    [Fact]
    public async Task Failed_commands_discard_their_changes_and_events()
    {
        var result = await SendAsync(new PingCommand(PingHandler.FailingMessage));

        Assert.Equal("Ping.Failed", result.Error?.Code);
        Assert.Equal(["handler"], _journal.Entries);
        _unitOfWork.Received(1).DiscardChanges();
    }

    [Fact]
    public async Task Queries_never_touch_the_unit_of_work()
    {
        await using var scope = _services.CreateAsyncScope();
        var result = await scope.ServiceProvider.GetRequiredService<ISender>().SendAsync(new PingQuery(), CancellationToken.None);

        Assert.Equal(42, result.Value);
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    public ValueTask DisposeAsync() => _services.DisposeAsync();

    private async Task<Result<string>> SendAsync(PingCommand command)
    {
        await using var scope = _services.CreateAsyncScope();
        return await scope.ServiceProvider.GetRequiredService<ISender>().SendAsync(command, CancellationToken.None);
    }
}
