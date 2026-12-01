using FluentValidation;

namespace Newsletter.Features.Telegram.Domain;

internal static class SubscriberRules
{
    public const int NameMaxLength = 80;

    public static IRuleBuilderOptions<T, string> ValidSubscriberName<T>(this IRuleBuilder<T, string> rule) =>
        rule.NotEmpty().MaximumLength(NameMaxLength);

    public static string FitName(string? name, long chatId)
    {
        var trimmed = string.IsNullOrWhiteSpace(name) ? $"Chat {chatId}" : name.Trim();
        return trimmed.Length <= NameMaxLength ? trimmed : trimmed[..NameMaxLength];
    }
}
