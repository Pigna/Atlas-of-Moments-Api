using System;
using System.Runtime.Serialization;

namespace AtlasOfMoments.Core.Timelines;

[DataContract]
public record DeleteTimelineResponse
{
    [DataMember]
    public required bool Success { get; set; }

    [DataMember]
    public required Guid DeletedTimelineId { get; set; }
}
