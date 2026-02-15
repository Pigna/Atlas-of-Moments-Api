using System.Collections.Generic;
using System.Runtime.Serialization;

namespace AtlasOfMoments.Core.Timelines;

[DataContract]
public class GetTimelinesResponse
{
    [DataMember]
    public IEnumerable<TimelineViewModel> Timelines { get; set; } = new List<TimelineViewModel>();
}
