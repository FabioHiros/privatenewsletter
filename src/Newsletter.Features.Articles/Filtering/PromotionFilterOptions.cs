namespace Newsletter.Features.Articles.Filtering;

internal sealed class PromotionFilterOptions
{
    public const string SectionName = "Articles:PromotionFilter";

    public List<string> KeepTitlePatterns { get; set; } = [];

    public List<string> BlockTitlePatterns { get; set; } = [];

    public List<string> BlockCategoryPatterns { get; set; } = [];

    public List<string> BlockUrlPatterns { get; set; } = [];
}
