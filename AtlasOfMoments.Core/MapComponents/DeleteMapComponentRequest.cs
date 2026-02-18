using System;
using Mediator;
using ResultWrapper;

namespace AtlasOfMoments.Core.MapComponents;

public record DeleteMapComponentRequest : IRequest<WrappedResult<DeleteMapComponentResponse, DeleteMapComponentError>>
{
    public required Guid Id { get; set; }
}
