using System;
using System.Runtime.Serialization;
using Mediator;
using ResultWrapper;

namespace AtlasOfMoments.Core.Timelines;

[DataContract]
public class PostTimelineRequest : IRequest<WrappedResult<PostTimelineResponse, PostTimelineError>>
{
    [DataMember]
    public required Guid UserId { get; set; }

    [DataMember]
    public required string Name { get; set; }

    [DataMember]
    public string? Description { get; set; }

    [DataMember]
    public bool IsPrimary { get; set; }
}
