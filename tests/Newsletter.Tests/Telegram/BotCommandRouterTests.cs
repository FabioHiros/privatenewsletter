using Newsletter.Features.Telegram.Bot;
using Newsletter.Features.Telegram.Commands;
using Newsletter.Kernel.Messaging;
using Newsletter.Kernel.Results;
using NSubstitute;

namespace Newsletter.Tests.Telegram;

public sealed class BotCommandRouterTests
{
    private const long Stranger = 99;
    private readonly ISender _sender = Substitute.For<ISender>();
    private readonly IBotCommand _private = Command("secret", allowsStrangers: false);

    public BotCommandRouterTests() =>
        _sender.SendAsync(Arg.Any<IRequest<bool>>(), Arg.Any<CancellationToken>()).Returns(Task.FromResult<Result<bool>>(false));

    private readonly IBotCommand _ask = Command(BotCommandRouter.ConversationCommand, allowsStrangers: false);

    private BotCommandRouter Router => new([new StartBotCommand(), _private, _ask], _sender);

    [Fact]
    public async Task Unknown_commands_get_the_help_text()
    {
        var reply = await Router.RouteAsync(new BotMessage(Stranger, "Ana", "/nope", null), CancellationToken.None);

        Assert.Contains("/secret", reply, StringComparison.Ordinal);
        Assert.Contains("/start", reply, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Strangers_can_start_and_learn_their_chat_id()
    {
        var reply = await Router.RouteAsync(new BotMessage(Stranger, "Ana", "/start", null), CancellationToken.None);

        Assert.Contains("<code>99</code>", reply, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Strangers_cannot_run_private_commands()
    {
        var reply = await Router.RouteAsync(new BotMessage(Stranger, "Ana", "/secret", null), CancellationToken.None);

        Assert.Contains("private", reply, StringComparison.Ordinal);
        await _private.DidNotReceive().ExecuteAsync(Arg.Any<BotRequest>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Subscribers_reach_commands_addressed_to_the_bot_by_name()
    {
        _sender.SendAsync(Arg.Any<IRequest<bool>>(), Arg.Any<CancellationToken>()).Returns(Task.FromResult<Result<bool>>(true));
        _private.ExecuteAsync(Arg.Any<BotRequest>(), Arg.Any<CancellationToken>()).Returns("ok");

        var reply = await Router.RouteAsync(new BotMessage(7, "Ana", "/SECRET@newsletter_bot  some args ", null), CancellationToken.None);

        Assert.Equal("ok", reply);
        await _private.Received(1).ExecuteAsync(new BotRequest(7, "Ana", "some args"), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Plain_messages_from_subscribers_go_to_the_assistant_with_the_quoted_message()
    {
        _sender.SendAsync(Arg.Any<IRequest<bool>>(), Arg.Any<CancellationToken>()).Returns(Task.FromResult<Result<bool>>(true));
        _ask.ExecuteAsync(Arg.Any<BotRequest>(), Arg.Any<CancellationToken>()).Returns("answer");

        var reply = await Router.RouteAsync(new BotMessage(7, "Ana", " why does this matter? ", "Rates hold steady"), CancellationToken.None);

        Assert.Equal("answer", reply);
        await _ask.Received(1).ExecuteAsync(new BotRequest(7, "Ana", "why does this matter?", "Rates hold steady"), Arg.Any<CancellationToken>());
    }

    private static IBotCommand Command(string name, bool allowsStrangers)
    {
        var command = Substitute.For<IBotCommand>();
        command.Name.Returns(name);
        command.Description.Returns($"{name} command");
        command.AllowsStrangers.Returns(allowsStrangers);
        return command;
    }
}
