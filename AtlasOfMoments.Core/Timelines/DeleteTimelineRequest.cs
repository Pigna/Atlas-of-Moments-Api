using System;
using Mediator;
using ResultWrapper;

namespace AtlasOfMoments.Core.Timelines;

public class DeleteTimelineRequest : IRequest<WrappedResult<DeleteTimelineResponse, DeleteTimelineError>>
{
    public required Guid Id { get; set; }
}
