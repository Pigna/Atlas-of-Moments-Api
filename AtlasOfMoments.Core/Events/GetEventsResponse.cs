using System.Collections.ObjectModel;
using System.Runtime.Serialization;

namespace AtlasOfMoments.Core.Events;

[DataContract]
public record GetEventsResponse
{
    [DataMember]
    public required Collection<EventViewModel> Events { get; set; }
}
