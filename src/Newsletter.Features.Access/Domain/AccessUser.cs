namespace Newsletter.Features.Access.Domain;

internal sealed class AccessUser
{
    public string Name { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;
}
