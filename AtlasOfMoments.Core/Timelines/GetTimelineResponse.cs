using System.Runtime.Serialization;

namespace AtlasOfMoments.Core.Timelines;

[DataContract]
public record GetTimelineResponse
{
    [DataMember]
    public required TimelineViewModel Timeline { get; set; }
}
