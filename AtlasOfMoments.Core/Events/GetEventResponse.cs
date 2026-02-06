using System.Runtime.Serialization;

namespace AtlasOfMoments.Core.Events;

[DataContract]
public record GetEventResponse
{
    [DataMember]
    public required EventViewModel Event { get; set; }
}
