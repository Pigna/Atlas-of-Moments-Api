using System;
using Mediator;
using ResultWrapper;

namespace AtlasOfMoments.Core.Users;

public record GetUserRequest : IRequest<WrappedResult<GetUserResponse, GetUserError>>
{
    public Guid Id { get; set; }
}
