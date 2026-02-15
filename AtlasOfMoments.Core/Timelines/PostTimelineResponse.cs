using System.Runtime.Serialization;

namespace AtlasOfMoments.Core.Timelines;

[DataContract]
public record PostTimelineResponse
{
    [DataMember]
    public required TimelineViewModel Timeline { get; set; }
}
