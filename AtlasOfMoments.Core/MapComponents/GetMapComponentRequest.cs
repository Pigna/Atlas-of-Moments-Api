using System;
using Mediator;
using ResultWrapper;

namespace AtlasOfMoments.Core.MapComponents;

public class GetMapComponentRequest : IRequest<WrappedResult<GetMapComponentResponse, GetMapComponentError>>
{
    public Guid Id { get; set; }
}
