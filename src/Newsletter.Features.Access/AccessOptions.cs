using Newsletter.Features.Access.Domain;

namespace Newsletter.Features.Access;

internal sealed class AccessOptions
{
    public const string SectionName = "Access";

    public List<AccessUser> Users { get; set; } = [];
}
