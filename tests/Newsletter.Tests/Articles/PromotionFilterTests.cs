using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Newsletter.Features.Articles.Feeds;
using Newsletter.Features.Articles.Filtering;

namespace Newsletter.Tests.Articles;

public sealed class PromotionFilterTests
{
    private static readonly PromotionFilter Filter = new(Options.Create(
        new ConfigurationBuilder()
            .AddJsonFile(Path.Combine(AppContext.BaseDirectory, "appsettings.json"))
            .Build()
            .GetSection(PromotionFilterOptions.SectionName)
            .Get<PromotionFilterOptions>()!));

    [Theory]
    [InlineData("The best last-minute deals to grab before Cyber Monday ends")]
    [InlineData("Bose’s latest QuietComfort Headphones are still nearly half off for Cyber Monday")]
    [InlineData("Exclusive deal: Score a 5% discount on CCL gaming PCs, including systems with the RTX 5070")]
    [InlineData("These TVs are selling for less than half price this Cyber Monday, with up to $1,200 off")]
    [InlineData("Our favorite headphones are down $112 for Cyber Monday")]
    [InlineData("Now Available on Steam - Angels Fall First, 10% off!")]
    [InlineData("Make the PC gamer in your life very happy with the best gift ideas under $50")]
    [InlineData("The Steam Deck OLED is on sale at its lowest price ever")]
    public void Shopping_posts_are_skipped(string title) => Assert.True(Filter.IsPromotion(Item(title)));

    [Theory]
    [InlineData("Valve update the Discounts & Events page for Black Friday sales")]
    [InlineData("itch.io Creator Day & Black Friday 2026 sale is live")]
    [InlineData("GOG Black Friday sale is live, plus multiple Lara Croft games enter the GOG Preservation Program")]
    [InlineData("Steam Winter Sale 2026 dates revealed")]
    [InlineData("The Steam Summer Sale is here")]
    [InlineData("Steam Next Fest returns in February with hundreds of demos")]
    public void Store_sale_events_are_kept(string title) => Assert.False(Filter.IsPromotion(Item(title, "Black Friday")));

    [Theory]
    [InlineData("Roblox signs licensing deal with PRS for Music")]
    [InlineData("Apple strikes deals with news publishers to make Siri AI more useful")]
    [InlineData("Staff at Grand Theft Auto maker Rockstar vote against union recognition deal")]
    [InlineData("GTA 6 hits $3.79 billion in its first day on sale")]
    [InlineData("Anthropic says it has cracked form of advanced data protection encryption")]
    public void Business_news_that_mentions_deals_or_sales_is_kept(string title) => Assert.False(Filter.IsPromotion(Item(title)));

    [Theory]
    [InlineData("Deals")]
    [InlineData("Verge Shopping")]
    [InlineData("Sponsored")]
    public void Shopping_categories_are_skipped(string category) =>
        Assert.True(Filter.IsPromotion(Item("Our favorite laptop for students", category)));

    [Fact]
    public void News_about_the_ad_business_is_kept() =>
        Assert.False(Filter.IsPromotion(Item("Why EA and Xbox are putting adverts in their games", "Advertising")));

    [Fact]
    public void Deal_sections_of_a_site_are_skipped() =>
        Assert.True(Filter.IsPromotion(new FeedItem("Our pick for students", "https://example.com/deals/laptops-students", "", null, [])));

    private static FeedItem Item(string title, params string[] categories) =>
        new(title, "https://example.com/news/story", string.Empty, null, categories);
}
