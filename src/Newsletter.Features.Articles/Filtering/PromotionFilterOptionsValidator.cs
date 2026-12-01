using Microsoft.Extensions.Options;

namespace Newsletter.Features.Articles.Filtering;

internal sealed class PromotionFilterOptionsValidator : IValidateOptions<PromotionFilterOptions>
{
    public ValidateOptionsResult Validate(string? name, PromotionFilterOptions options)
    {
        var broken = options.KeepTitlePatterns
            .Concat(options.BlockTitlePatterns)
            .Concat(options.BlockCategoryPatterns)
            .Concat(options.BlockUrlPatterns)
            .Where(pattern => !IsValid(pattern))
            .ToList();

        return broken.Count == 0
            ? ValidateOptionsResult.Success
            : ValidateOptionsResult.Fail($"Invalid regular expressions under {PromotionFilterOptions.SectionName}: {string.Join(" | ", broken)}");
    }

    private static bool IsValid(string pattern)
    {
        try
        {
            _ = PromotionFilter.Compile([pattern]);
            return true;
        }
        catch (ArgumentException)
        {
            return false;
        }
    }
}
