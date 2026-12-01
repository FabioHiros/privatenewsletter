using FluentValidation;

namespace Newsletter.Features.Telegram.Domain;

internal static class SubscriberRules
{
    public const int NameMaxLength = 80;

    public static IRuleBuilderOptions<T, string> ValidSubscriberName<T>(this IRuleBuilder<T, string> rule) =>
        rule.NotEmpty().MaximumLength(NameMaxLength);
}
