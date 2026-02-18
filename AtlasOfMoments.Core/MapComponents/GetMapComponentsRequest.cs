using Mediator;
using ResultWrapper;

namespace AtlasOfMoments.Core.MapComponents;

public record GetMapComponentsRequest : IRequest<WrappedResult<GetMapComponentsResponse, GetMapComponentsError>>
{
}
