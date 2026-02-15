using System;
using System.Runtime.Serialization;
using Mediator;
using ResultWrapper;

namespace AtlasOfMoments.Core.Moments;

[DataContract]
public class PutMomentRequest : IRequest<WrappedResult<PutMomentResponse, PutMomentError>>
{
    [DataMember]
    public required Guid Id { get; set; }

    [DataMember]
    public required string Title { get; set; }

    [DataMember]
    public string Description { get; set; } = string.Empty;

    [DataMember]
    public required DateTime Date { get; set; }
}
