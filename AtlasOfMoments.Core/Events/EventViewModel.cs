using System;
using System.Runtime.Serialization;

namespace AtlasOfMoments.Core.Events;

[DataContract]
public record EventViewModel
{
    [DataMember]
    public required Guid Id { get; set; }

    [DataMember]
    public required string Title { get; set; }
    
    [DataMember]
    public required string Description { get; set; }
    
    [DataMember]
    public required DateTime Date { get; set; }
}
