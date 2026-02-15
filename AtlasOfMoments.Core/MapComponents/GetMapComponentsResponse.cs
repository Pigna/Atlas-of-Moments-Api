using System.Collections.Generic;
using System.Runtime.Serialization;

namespace AtlasOfMoments.Core.MapComponents;

[DataContract]
public class GetMapComponentsResponse
{
    [DataMember]
    public IEnumerable<MapComponentViewModel> MapComponents { get; set; } = new List<MapComponentViewModel>();
}
