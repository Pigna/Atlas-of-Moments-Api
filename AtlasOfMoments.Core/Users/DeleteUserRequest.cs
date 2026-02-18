using System;
using Mediator;
using ResultWrapper;

namespace AtlasOfMoments.Core.Users;

public record DeleteUserRequest : IRequest<WrappedResult<DeleteUserResponse, DeleteUserError>>
{
    public required Guid Id { get; set; }
}
