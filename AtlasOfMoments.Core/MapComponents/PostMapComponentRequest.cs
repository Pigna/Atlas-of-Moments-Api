using System;
using System.Runtime.Serialization;
using Mediator;
using ResultWrapper;

namespace AtlasOfMoments.Core.MapComponents;

[DataContract]
public class PostMapComponentRequest : IRequest<WrappedResult<PostMapComponentResponse, PostMapComponentError>>
{
    [DataMember]
    public required Guid UserId { get; set; }

    [DataMember]
    public required string Name { get; set; }

    [DataMember]
    public string? MapType { get; set; }

    [DataMember]
    public int NestingLevel { get; set; }

    [DataMember]
    public Guid? ParentComponentId { get; set; }
}
