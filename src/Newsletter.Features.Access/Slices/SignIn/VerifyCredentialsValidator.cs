using FluentValidation;

namespace Newsletter.Features.Access.Slices.SignIn;

internal sealed class VerifyCredentialsValidator : AbstractValidator<VerifyCredentialsQuery>
{
    public VerifyCredentialsValidator()
    {
        RuleFor(query => query.Name).NotEmpty();
        RuleFor(query => query.Password).NotEmpty();
    }
}
