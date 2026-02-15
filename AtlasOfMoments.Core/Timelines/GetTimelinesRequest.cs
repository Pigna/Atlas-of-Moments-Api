using Mediator;
using ResultWrapper;

namespace AtlasOfMoments.Core.Timelines;

public class GetTimelinesRequest : IRequest<WrappedResult<GetTimelinesResponse, GetTimelinesError>>
{
}
