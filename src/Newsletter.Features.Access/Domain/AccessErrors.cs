using Newsletter.Kernel.Results;

namespace Newsletter.Features.Access.Domain;

internal static class AccessErrors
{
    public static Error InvalidCredentials { get; } =
        Error.Validation("Access.InvalidCredentials", "Wrong name or password.");

    public static Error NoUsers { get; } =
        Error.Validation("Access.NoUsers", "No users are configured yet. Generate a password hash at /access/hash and add it to Access:Users.");

    public static Error Locked { get; } =
        Error.Validation("Access.Locked", "Sign in first: hashes can only be generated anonymously before the first user exists.");
}
