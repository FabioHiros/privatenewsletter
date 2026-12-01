namespace Newsletter.Features.Articles;

internal sealed class ArticlesOptions
{
    public const string SectionName = "Articles";

    public int MaxPerSource { get; set; } = 8;

    public int MaxAgeHours { get; set; } = 36;

    public int MaxContentCharacters { get; set; } = 6000;

    public int FullTextThreshold { get; set; } = 1200;

    public string UserAgent { get; set; } = "PersonalNewsletter/1.0 (+self-hosted digest)";
}
