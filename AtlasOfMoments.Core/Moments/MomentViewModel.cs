using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace AtlasOfMoments.Core.Moments;

[DataContract]
public record MomentViewModel
{
    [DataMember]
    public required Guid Id { get; init; }

    [DataMember]
    public required string Title { get; init; }

    [DataMember]
    public required DateTime DateTime { get; init; }

    [DataMember]
    public string? Description { get; init; }

    [DataMember]
    public string? LocationName { get; init; }

    [DataMember]
    public decimal? Latitude { get; init; }

    [DataMember]
    public decimal? Longitude { get; init; }

    [DataMember]
    public DateTime? EndDateTime { get; init; }

    [DataMember]
    public required string PrivacySetting { get; init; }

    [DataMember]
    public string? PersonalHighlights { get; init; }

    [DataMember]
    public required bool IsOriginal { get; init; }

    [DataMember]
    public required Guid CreatedByUserId { get; init; }

    [DataMember]
    public required string CreatedByUsername { get; init; }

    [DataMember]
    public Guid? MomentTypeId { get; init; }

    [DataMember]
    public string? MomentTypeName { get; init; }

    [DataMember]
    public Guid? OriginalMomentId { get; init; }

    [DataMember]
    public required DateTime CreatedAt { get; init; }

    [DataMember]
    public required DateTime UpdatedAt { get; init; }

    [DataMember]
    public List<MomentMediaViewModel> Media { get; init; } = [];

    [DataMember]
    public List<MomentActorViewModel> Actors { get; init; } = [];

    [DataMember]
    public List<TagViewModel> Tags { get; init; } = [];

    [DataMember]
    public List<Guid> TimelineIds { get; init; } = [];
}

