using System;
using System.Runtime.Serialization;
using Mediator;
using ResultWrapper;

namespace AtlasOfMoments.Core.Moments;

[DataContract]
public record GetMomentsByTimelineRequest : IRequest<WrappedResult<GetMomentsByTimelineResponse, GetMomentsByTimelineError>>
{
    [DataMember]
    public required Guid TimelineId { get; init; }
}

