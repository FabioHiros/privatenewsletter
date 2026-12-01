using Newsletter.Features.Telegram.Bot;
using Newsletter.Features.Telegram.Commands;
using Newsletter.Features.Telegram.Domain;
using Newsletter.Kernel.Messaging;
using Newsletter.Kernel.Results;
using NSubstitute;

namespace Newsletter.Tests.Telegram;

public sealed class BotCommandRouterTests
{
    private const long Chat = 99;
    private readonly ISender _sender = Substitute.For<ISender>();
    private readonly IBotCommand _status = Command("status", ChatAccess.Subscriber);
    private readonly IBotCommand _ask = Command(BotCommandRouter.ConversationCommand, ChatAccess.Trusted);

    public BotCommandRouterTests() => As(ChatAccess.Stranger);

    private BotCommandRouter Router => new([new StartBotCommand(), _status, _ask], _sender);

    [Fact]
    public async Task Help_only_lists_what_the_chat_may_use()
    {
        var reply = await RouteAsync("/nope");

        Assert.Contains("/start", reply, StringComparison.Ordinal);
        Assert.DoesNotContain("/status", reply, StringComparison.Ordinal);
        Assert.DoesNotContain("/ask", reply, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Strangers_can_start_and_learn_their_chat_id()
    {
        var reply = await RouteAsync("/start");

        Assert.Contains("<code>99</code>", reply, StringComparison.Ordinal);
        Assert.Contains("/subscribe", reply, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Strangers_are_asked_to_subscribe_before_using_subscriber_commands()
    {
        var reply = await RouteAsync("/status");

        Assert.Contains("/subscribe", reply, StringComparison.Ordinal);
        await _status.DidNotReceive().ExecuteAsync(Arg.Any<BotRequest>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Subscribers_cannot_chat_with_the_assistant_until_approved()
    {
        As(ChatAccess.Subscriber);

        var reply = await RouteAsync("what happened today?");

        Assert.Contains("approve", reply, StringComparison.Ordinal);
        Assert.Contains("<code>99</code>", reply, StringComparison.Ordinal);
        await _ask.DidNotReceive().ExecuteAsync(Arg.Any<BotRequest>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Subscribers_reach_commands_addressed_to_the_bot_by_name()
    {
        As(ChatAccess.Subscriber);
        _status.ExecuteAsync(Arg.Any<BotRequest>(), Arg.Any<CancellationToken>()).Returns("ok");

        var reply = await RouteAsync("/STATUS@newsletter_bot  some args ");

        Assert.Equal("ok", reply);
        await _status.Received(1).ExecuteAsync(new BotRequest(Chat, "Ana", "some args"), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Plain_messages_from_trusted_chats_go_to_the_assistant_with_the_quoted_message()
    {
        As(ChatAccess.Trusted);
        _ask.ExecuteAsync(Arg.Any<BotRequest>(), Arg.Any<CancellationToken>()).Returns("answer");

        var reply = await Router.RouteAsync(new BotMessage(Chat, "Ana", " why does this matter? ", "Rates hold steady"), CancellationToken.None);

        Assert.Equal("answer", reply);
        await _ask.Received(1).ExecuteAsync(new BotRequest(Chat, "Ana", "why does this matter?", "Rates hold steady"), Arg.Any<CancellationToken>());
    }

    private Task<string> RouteAsync(string text) => Router.RouteAsync(new BotMessage(Chat, "Ana", text, null), CancellationToken.None);

    private void As(ChatAccess access) =>
        _sender.SendAsync(Arg.Any<IRequest<ChatAccess>>(), Arg.Any<CancellationToken>()).Returns(Task.FromResult<Result<ChatAccess>>(access));

    private static IBotCommand Command(string name, ChatAccess requiredAccess)
    {
        var command = Substitute.For<IBotCommand>();
        command.Name.Returns(name);
        command.Description.Returns($"{name} command");
        command.RequiredAccess.Returns(requiredAccess);
        return command;
    }
}
