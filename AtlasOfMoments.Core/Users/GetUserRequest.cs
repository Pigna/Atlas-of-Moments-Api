using System;
using Mediator;
using ResultWrapper;

namespace AtlasOfMoments.Core.Users;

public class GetUserRequest : IRequest<WrappedResult<GetUserResponse, GetUserError>>
{
    public Guid Id { get; set; }
}
