using System.Runtime.Serialization;

namespace AtlasOfMoments.Core.Timelines;

[DataContract]
public class PutTimelineResponse
{
    [DataMember]
    public required TimelineViewModel Timeline { get; set; }
}
