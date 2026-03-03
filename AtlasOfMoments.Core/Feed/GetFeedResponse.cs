using System.Collections.Generic;
using System.Runtime.Serialization;
using AtlasOfMoments.Core.Moments;

namespace AtlasOfMoments.Core.Feed;

[DataContract]
public record GetFeedResponse
{
    [DataMember]
    public IList<MomentViewModel> Moments { get; set; } = [];

    [DataMember]
    public int TotalCount { get; set; }

    [DataMember]
    public int Page { get; set; }

    [DataMember]
    public int PageSize { get; set; }

    [DataMember]
    public int TotalPages { get; set; }

    [DataMember]
    public string? MapName { get; set; }
}

