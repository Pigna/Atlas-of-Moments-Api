using System;
using System.Runtime.Serialization;

namespace AtlasOfMoments.Core.Moments;

[DataContract]
public record MomentViewModel
{
    [DataMember]
    public required Guid Id { get; set; }

    [DataMember]
    public required string Title { get; set; }

    [DataMember]
    public required DateTime DateTime { get; set; }

    [DataMember]
    public required string? Description { get; set; }
}

// Note: Consider renaming to MomentViewModel in a later pass; API currently expects MomentViewModel properties.
