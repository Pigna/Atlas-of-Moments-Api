using Mediator;
using ResultWrapper;

namespace AtlasOfMoments.Core.Users;

public record GetUsersRequest : IRequest<WrappedResult<GetUsersResponse, GetUsersError>>
{
}
