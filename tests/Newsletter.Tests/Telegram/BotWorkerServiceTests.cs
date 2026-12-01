using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Newsletter.Features.Telegram;
using Newsletter.Features.Telegram.Bot;

namespace Newsletter.Tests.Telegram;

public sealed class BotWorkerServiceTests
{
    [Fact]
    public async Task A_slow_message_does_not_hold_up_the_next_one()
    {
        var processor = new GatedProcessor();
        var inbox = new BotInbox();
        using var service = new BotWorkerService(
            inbox, processor, Options.Create(new TelegramOptions { MaxConcurrentMessages = 2 }), NullLogger<BotWorkerService>.Instance);
        await service.StartAsync(CancellationToken.None);

        inbox.Post(Message("slow question"));
        inbox.Post(Message("quick question"));

        var finished = await processor.QuickDone.Task.WaitAsync(TimeSpan.FromSeconds(5));
        Assert.Equal("quick question", finished);
        Assert.False(processor.SlowDone.Task.IsCompleted);

        processor.ReleaseSlow.SetResult();
        await processor.SlowDone.Task.WaitAsync(TimeSpan.FromSeconds(5));
        await service.StopAsync(CancellationToken.None);
    }

    [Fact]
    public async Task A_failing_message_does_not_stop_the_workers()
    {
        var processor = new GatedProcessor();
        var inbox = new BotInbox();
        using var service = new BotWorkerService(
            inbox, processor, Options.Create(new TelegramOptions { MaxConcurrentMessages = 1 }), NullLogger<BotWorkerService>.Instance);
        await service.StartAsync(CancellationToken.None);

        inbox.Post(Message("boom"));
        inbox.Post(Message("quick question"));

        Assert.Equal("quick question", await processor.QuickDone.Task.WaitAsync(TimeSpan.FromSeconds(5)));
        await service.StopAsync(CancellationToken.None);
    }

    private static BotMessage Message(string text) => new(7, "Ana", text, null);

    private sealed class GatedProcessor : IBotMessageProcessor
    {
        public TaskCompletionSource ReleaseSlow { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public TaskCompletionSource<string> SlowDone { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public TaskCompletionSource<string> QuickDone { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public async Task ProcessAsync(BotMessage message, CancellationToken cancellationToken)
        {
            switch (message.Text)
            {
                case "slow question":
                    await ReleaseSlow.Task.WaitAsync(cancellationToken);
                    SlowDone.SetResult(message.Text);
                    break;
                case "boom":
                    throw new InvalidOperationException("The AI provider exploded.");
                default:
                    QuickDone.SetResult(message.Text);
                    break;
            }
        }
    }
}
