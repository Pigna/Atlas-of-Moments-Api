using System.Runtime.Serialization;

namespace AtlasOfMoments.Core.MapComponents;

[DataContract]
public class PutMapComponentResponse
{
    [DataMember]
    public required MapComponentViewModel MapComponent { get; set; }
}
