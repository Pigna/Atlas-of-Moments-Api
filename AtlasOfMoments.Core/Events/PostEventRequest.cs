using System;
using Mediator;
using System.Runtime.Serialization;
using ResultWrapper;

namespace AtlasOfMoments.Core.Events;

[DataContract]
public class PostEventRequest : IRequest<WrappedResult<PostEventResponse, PostEventError>>
{
    [DataMember]
    public required string Title { get; set; }
    
    [DataMember]
    public string Description { get; set; } = string.Empty;
    
    [DataMember]
    public required DateTime Date { get; set; }
}
