using System;
using System.Runtime.Serialization;
using Mediator;
using ResultWrapper;

namespace AtlasOfMoments.Core.Moments;

[DataContract]
public class PostMomentRequest : IRequest<WrappedResult<PostMomentResponse, PostMomentError>>
{
    [DataMember]
    public required string Title { get; set; }

    [DataMember]
    public string Description { get; set; } = string.Empty;

    [DataMember]
    public required DateTime DateTime { get; set; }
}
