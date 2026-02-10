using System;
using Mediator;
using System.Runtime.Serialization;
using ResultWrapper;

namespace AtlasOfMoments.Core.Events;

[DataContract]
public class PutEventRequest : IRequest<WrappedResult<PutEventResponse, PutEventError>>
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
