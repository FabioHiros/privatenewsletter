using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Newsletter.Features.Articles.Content;
using Newsletter.Features.Articles.Feeds;
using Newsletter.Features.Articles.Filtering;
using Newsletter.Features.Articles.Slices.FetchArticles;
using Newsletter.Kernel.Modules;

namespace Newsletter.Features.Articles;

public sealed class ArticlesFeature : IFeatureModule
{
    public void AddServices(IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<ArticlesOptions>().BindConfiguration(ArticlesOptions.SectionName);
        services.AddScoped<SourceIngestor>();
        services.AddOptions<PromotionFilterOptions>().BindConfiguration(PromotionFilterOptions.SectionName).ValidateOnStart();
        services.AddSingleton<IValidateOptions<PromotionFilterOptions>, PromotionFilterOptionsValidator>();
        services.AddSingleton<PromotionFilter>();

        services.AddHttpClient<IFeedReader, SyndicationFeedReader>(ConfigureClient).AddStandardResilienceHandler();
        services.AddHttpClient<IArticleContentExtractor, HtmlArticleContentExtractor>(ConfigureClient).AddStandardResilienceHandler();
        services.AddHttpClient<IFeedDiscoverer, FeedDiscoverer>(ConfigureClient).AddStandardResilienceHandler();
    }

    private static void ConfigureClient(IServiceProvider services, HttpClient client)
    {
        var options = services.GetRequiredService<IOptions<ArticlesOptions>>().Value;
        client.DefaultRequestHeaders.UserAgent.ParseAdd(options.UserAgent);
    }
}
