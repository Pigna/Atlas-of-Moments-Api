using System.Runtime.Serialization;

namespace AtlasOfMoments.Core.MapComponents;

[DataContract]
public record GetMapComponentResponse
{
    [DataMember]
    public required MapComponentViewModel MapComponent { get; set; }
}
