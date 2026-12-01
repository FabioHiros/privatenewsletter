using Newsletter.Kernel.Messaging;
#if (result == "Unit")
using Newsletter.Kernel.Results;
#endif

namespace Newsletter.Features.FeatureName.Slices.SliceName;

internal sealed record SliceNameCommand : ICommand<ResultType>;
