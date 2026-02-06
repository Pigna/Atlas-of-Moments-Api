using System.Runtime.Serialization;

namespace AtlasOfMoments.Core.Events;

[DataContract]
public record PostEventResponse
{
    [DataMember]
    public required EventViewModel Event { get; set; }
}
