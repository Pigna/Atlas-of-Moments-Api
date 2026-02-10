using System;
using Mediator;
using ResultWrapper;

namespace AtlasOfMoments.Core.Events;

public class GetEventRequest : IRequest<WrappedResult<GetEventResponse, GetEventError>>
{
    public required Guid Id { get; set; }
}
