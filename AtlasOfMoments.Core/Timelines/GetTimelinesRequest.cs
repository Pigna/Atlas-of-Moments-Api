using Mediator;
using ResultWrapper;

namespace AtlasOfMoments.Core.Timelines;

public record GetTimelinesRequest : IRequest<WrappedResult<GetTimelinesResponse, GetTimelinesError>>
{
}
