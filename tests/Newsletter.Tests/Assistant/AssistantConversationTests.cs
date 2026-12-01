using Microsoft.Extensions.DependencyInjection;
using Newsletter.Ai.Abstractions;
using Newsletter.Features.Articles.Feeds;
using Newsletter.Features.Assistant.Contracts;
using Newsletter.Features.Editions.Slices.RunEdition;
using Newsletter.Features.Sources.Contracts;
using Newsletter.Tests.Integration;

namespace Newsletter.Tests.Assistant;

public sealed class AssistantConversationTests : IAsyncLifetime
{
    private const string Chat = "test:1";
    private readonly ScriptedAiProvider _ai = new();
    private FeatureTestHost _host = null!;

    public async Task InitializeAsync() =>
        _host = await FeatureTestHost.StartAsync(services => services.AddKeyedSingleton<IAiProvider>(AiPurposes.Assistant, _ai));

    public async Task DisposeAsync() => await _host.DisposeAsync();

    [Fact]
    public async Task Asking_to_follow_a_website_adds_it_as_a_source()
    {
        _host.Feed.Items.Add(Item("Hello from Example"));
        _ai.CallTool("add_source", """{"url": "example.org", "name": "Example Org"}""");
        _ai.Reply("Done, I'm following Example Org now.");

        var answer = await _host.SendAsync(new AskAssistantCommand(Chat, "please follow example.org", QuotedText: null));

        Assert.Equal("Done, I'm following Example Org now.", answer.Value);
        var sources = (await _host.SendAsync(new ListSourcesQuery(EnabledOnly: false))).Value;
        Assert.Contains(sources, source => source is { Name: "Example Org", FeedUrl: "https://example.org/feed" });
        Assert.Contains("Hello from Example", ToolResults(_ai.Chats[^1]), StringComparison.Ordinal);
    }

    [Fact]
    public async Task The_assistant_can_find_and_read_saved_articles()
    {
        await _host.SendAsync(new CreateSourceCommand("Example", "https://example.com/feed.xml"));
        _host.Feed.Items.Add(Item("Rates hold steady"));
        await _host.SendAsync(new RunEditionCommand());
        _ai.CallTool("search_articles", """{"query": "rates"}""");
        _ai.Reply("The central bank held rates.");

        await _host.SendAsync(new AskAssistantCommand(Chat, "what happened with rates?", QuotedText: null));

        Assert.Contains("Rates hold steady", ToolResults(_ai.Chats[^1]), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Follow_up_questions_see_earlier_turns_until_the_conversation_is_cleared()
    {
        _ai.Reply("First answer.");
        _ai.Reply("Second answer.");
        _ai.Reply("Third answer.");

        await _host.SendAsync(new AskAssistantCommand(Chat, "first question", QuotedText: "a quoted digest"));
        _host.Clock.Advance(TimeSpan.FromMinutes(1));
        await _host.SendAsync(new AskAssistantCommand(Chat, "second question", QuotedText: null));
        await _host.SendAsync(new ClearConversationCommand(Chat));
        await _host.SendAsync(new AskAssistantCommand(Chat, "third question", QuotedText: null));

        var second = _ai.Chats[1].Messages;
        Assert.Contains(second, message => message.Role == AiRole.User && message.Text.Contains("a quoted digest", StringComparison.Ordinal));
        Assert.Contains(second, message => message is { Role: AiRole.Assistant, Text: "First answer." });
        Assert.Equal([AiRole.System, AiRole.User], _ai.Chats[2].Messages.Select(message => message.Role));
    }

    [Fact]
    public async Task Tool_mistakes_are_reported_back_to_the_model_instead_of_failing()
    {
        _ai.CallTool("launch_rockets", "{}");
        _ai.CallTool("read_article", "not json");
        _ai.Reply("Sorry about that.");

        var answer = await _host.SendAsync(new AskAssistantCommand(Chat, "do something odd", QuotedText: null));

        Assert.Equal("Sorry about that.", answer.Value);
        Assert.Contains("no tool named 'launch_rockets'", ToolResults(_ai.Chats[1]), StringComparison.Ordinal);
        Assert.Contains("article_id must be", ToolResults(_ai.Chats[2]), StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_model_that_keeps_calling_tools_is_made_to_answer()
    {
        for (var round = 0; round < 10; round++)
        {
            _ai.CallTool("list_sources", "{}");
        }

        await _host.SendAsync(new AskAssistantCommand(Chat, "loop forever", QuotedText: null));

        Assert.Empty(_ai.Chats[^1].Tools);
        Assert.True(_ai.Chats.Count <= 7);
    }

    private static string ToolResults(AiChat chat) =>
        string.Join('\n', chat.Messages.Where(message => message.Role == AiRole.Tool).Select(message => message.Text));

    private static FeedItem Item(string title) =>
        new(title, $"https://example.com/{Uri.EscapeDataString(title)}", "The central bank kept rates unchanged.", FeatureTestHost.Start.AddHours(-1), []);
}
