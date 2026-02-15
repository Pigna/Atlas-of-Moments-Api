using System;
using Mediator;
using ResultWrapper;

namespace AtlasOfMoments.Core.Timelines;

public class GetTimelineRequest : IRequest<WrappedResult<GetTimelineResponse, GetTimelineError>>
{
    public Guid Id { get; set; }
}
