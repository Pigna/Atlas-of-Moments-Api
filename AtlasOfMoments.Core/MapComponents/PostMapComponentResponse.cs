using System.Runtime.Serialization;

namespace AtlasOfMoments.Core.MapComponents;

[DataContract]
public record PostMapComponentResponse
{
    [DataMember]
    public required MapComponentViewModel MapComponent { get; set; }
}
