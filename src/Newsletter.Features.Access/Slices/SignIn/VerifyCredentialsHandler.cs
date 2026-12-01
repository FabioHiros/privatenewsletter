using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Newsletter.Features.Access.Domain;
using Newsletter.Kernel.Messaging;
using Newsletter.Kernel.Results;

namespace Newsletter.Features.Access.Slices.SignIn;

internal sealed class VerifyCredentialsHandler(IOptionsMonitor<AccessOptions> options, IPasswordHasher<AccessUser> hasher)
    : IHandler<VerifyCredentialsQuery, ClaimsPrincipal>
{
    private static readonly Lazy<AccessUser> Decoy = new(() => new AccessUser
    {
        PasswordHash = new PasswordHasher<AccessUser>().HashPassword(new AccessUser(), Guid.CreateVersion7().ToString()),
    });

    public Task<Result<ClaimsPrincipal>> HandleAsync(VerifyCredentialsQuery request, CancellationToken cancellationToken)
    {
        var users = options.CurrentValue.Users;
        if (users.Count == 0)
        {
            return Task.FromResult<Result<ClaimsPrincipal>>(AccessErrors.NoUsers);
        }

        var user = users.FirstOrDefault(candidate => string.Equals(candidate.Name, request.Name.Trim(), StringComparison.OrdinalIgnoreCase));
        var verdict = Verify(user ?? Decoy.Value, request.Password);
        if (user is null || verdict == PasswordVerificationResult.Failed)
        {
            return Task.FromResult<Result<ClaimsPrincipal>>(AccessErrors.InvalidCredentials);
        }

        var identity = new ClaimsIdentity([new Claim(ClaimTypes.Name, user.Name)], CookieAuthenticationDefaults.AuthenticationScheme);
        return Task.FromResult<Result<ClaimsPrincipal>>(new ClaimsPrincipal(identity));
    }

    private PasswordVerificationResult Verify(AccessUser user, string password)
    {
        try
        {
            return hasher.VerifyHashedPassword(user, user.PasswordHash, password);
        }
        catch (FormatException)
        {
            return PasswordVerificationResult.Failed;
        }
    }
}
