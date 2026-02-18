using System;
using Mediator;
using ResultWrapper;

namespace AtlasOfMoments.Core.MapComponents;

public record GetMapComponentRequest : IRequest<WrappedResult<GetMapComponentResponse, GetMapComponentError>>
{
    public Guid Id { get; set; }
}
