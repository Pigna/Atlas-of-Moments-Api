using System.Runtime.Serialization;

namespace AtlasOfMoments.Core.Events;

[DataContract]
public record PutEventResponse
{
    [DataMember]
    public required EventViewModel Event { get; set; }
}
