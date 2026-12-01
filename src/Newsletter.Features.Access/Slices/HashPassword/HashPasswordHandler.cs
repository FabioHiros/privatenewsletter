using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Newsletter.Features.Access.Domain;
using Newsletter.Kernel.Messaging;
using Newsletter.Kernel.Results;

namespace Newsletter.Features.Access.Slices.HashPassword;

internal sealed class HashPasswordHandler(IOptionsMonitor<AccessOptions> options, IPasswordHasher<AccessUser> hasher)
    : IHandler<HashPasswordQuery, string>
{
    public Task<Result<string>> HandleAsync(HashPasswordQuery request, CancellationToken cancellationToken)
    {
        if (options.CurrentValue.Users.Count > 0 && !request.CallerIsSignedIn)
        {
            return Task.FromResult<Result<string>>(AccessErrors.Locked);
        }

        var hash = hasher.HashPassword(new AccessUser(), request.Password);
        return Task.FromResult<Result<string>>(hash);
    }
}
