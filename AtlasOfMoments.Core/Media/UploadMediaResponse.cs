using System.Runtime.Serialization;

namespace AtlasOfMoments.Core.Media;

[DataContract]
public record UploadMediaResponse
{
    [DataMember]
    public required string MediaUrl { get; init; }

    [DataMember]
    public required string MediaType { get; init; } //TODO: Should be enum "Image" or "Video"
}

