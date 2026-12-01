using Newsletter.Features.Sources.Domain;
using Newsletter.Kernel.Persistence;

namespace Newsletter.Features.Sources.Storage;

internal sealed class SourcesByName : Specification<Source>
{
    public SourcesByName(bool enabledOnly)
    {
        if (enabledOnly)
        {
            Where(source => source.IsEnabled);
        }

        OrderBy(source => source.Name);
    }
}
