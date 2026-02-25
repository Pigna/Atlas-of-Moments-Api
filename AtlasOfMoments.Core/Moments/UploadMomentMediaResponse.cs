using System.Runtime.Serialization;

namespace AtlasOfMoments.Core.Moments;

[DataContract]
public record UploadMomentMediaResponse
{
    [DataMember]
    public required string MediaUrl { get; init; }

    [DataMember]
    public required string MediaType { get; init; } // "Image" or "Video"
}

