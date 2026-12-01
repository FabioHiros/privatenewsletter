using FluentValidation;

namespace Newsletter.Features.Sources.Domain;

internal static class SourceRules
{
    public const int NameMaxLength = 120;
    public const int FeedUrlMaxLength = 500;

    public static IRuleBuilderOptions<T, string> ValidSourceName<T>(this IRuleBuilder<T, string> rule) =>
        rule.NotEmpty().MaximumLength(NameMaxLength);

    public static IRuleBuilderOptions<T, string> ValidFeedUrl<T>(this IRuleBuilder<T, string> rule) =>
        rule.NotEmpty()
            .MaximumLength(FeedUrlMaxLength)
            .Must(url => Uri.TryCreate(url, UriKind.Absolute, out var uri) && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
            .WithMessage("Feed URL must be an absolute http(s) address.");
}
