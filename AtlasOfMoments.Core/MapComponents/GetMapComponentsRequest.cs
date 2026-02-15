using Mediator;
using ResultWrapper;

namespace AtlasOfMoments.Core.MapComponents;

public class GetMapComponentsRequest : IRequest<WrappedResult<GetMapComponentsResponse, GetMapComponentsError>>
{
}
