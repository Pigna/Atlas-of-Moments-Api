using System;
using System.Runtime.Serialization;
using Mediator;
using ResultWrapper;

namespace AtlasOfMoments.Core.MapComponents;

[DataContract]
public class PutMapComponentRequest : IRequest<WrappedResult<PutMapComponentResponse, PutMapComponentError>>
{
    [DataMember]
    public required Guid Id { get; set; }

    [DataMember]
    public required string Name { get; set; }

    [DataMember]
    public string? MapType { get; set; }

    [DataMember]
    public int NestingLevel { get; set; }
}
