using FluentValidation;

namespace Newsletter.Features.Access.Slices.HashPassword;

internal sealed class HashPasswordValidator : AbstractValidator<HashPasswordQuery>
{
    public const int MinimumLength = 10;

    public HashPasswordValidator() =>
        RuleFor(query => query.Password).NotEmpty().MinimumLength(MinimumLength);
}
