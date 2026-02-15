using System;
using System.Runtime.Serialization;
using Mediator;
using ResultWrapper;

namespace AtlasOfMoments.Core.Timelines;

[DataContract]
public class PutTimelineRequest : IRequest<WrappedResult<PutTimelineResponse, PutTimelineError>>
{
    [DataMember]
    public required Guid Id { get; set; }

    [DataMember]
    public required string Name { get; set; }

    [DataMember]
    public string? Description { get; set; }

    [DataMember]
    public bool IsPrimary { get; set; }
}
