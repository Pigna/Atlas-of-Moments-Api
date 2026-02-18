using System;
using Mediator;
using ResultWrapper;

namespace AtlasOfMoments.Core.Timelines;

public record GetTimelineRequest : IRequest<WrappedResult<GetTimelineResponse, GetTimelineError>>
{
    public Guid Id { get; set; }
}
