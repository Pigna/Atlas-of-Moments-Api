using System.Collections.Generic;
using System.Runtime.Serialization;

namespace AtlasOfMoments.Core.Moments;

[DataContract]
public class GetMomentsResponse
{
    [DataMember]
    public IList<MomentViewModel> Moments { get; set; } = [];
}
