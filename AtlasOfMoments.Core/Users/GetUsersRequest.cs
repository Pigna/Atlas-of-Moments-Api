using Mediator;
using ResultWrapper;

namespace AtlasOfMoments.Core.Users;

public class GetUsersRequest : IRequest<WrappedResult<GetUsersResponse, GetUsersError>>
{
}
