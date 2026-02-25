using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.Serialization;
using FluentValidation;
using Mediator;
using ResultWrapper;

namespace AtlasOfMoments.Core.Moments;

[DataContract]
public record UploadMomentMediaRequest : IRequest<WrappedResult<UploadMomentMediaResponse, UploadMomentMediaError>>
{
    [DataMember]
    public required Guid UserId { get; init; } // TODO: Replace with Auth0 user ID when authentication is implemented

    [DataMember]
    public required string FileName { get; init; }

    [DataMember]
    public required string ContentType { get; init; }

    [DataMember]
    public required byte[] FileContent { get; init; }
}

[SuppressMessage("Microsoft.Performance", "CA1812: Avoid uninstantiated internal classes", Justification = "Used by FluentValidation")]
internal sealed class UploadMomentMediaRequestValidator : AbstractValidator<UploadMomentMediaRequest>
{
    private static readonly string[] AllowedImageTypes = ["image/jpeg", "image/jpg", "image/png", "image/gif", "image/webp"];
    private static readonly string[] AllowedVideoTypes = ["video/mp4", "video/mpeg", "video/quicktime", "video/webm"];
    private const long MaxFileSizeBytes = 100 * 1024 * 1024; // 100 MB

    public UploadMomentMediaRequestValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty();

        RuleFor(x => x.FileName)
            .NotEmpty()
            .MaximumLength(255);

        RuleFor(x => x.ContentType)
            .NotEmpty()
            .Must(ct => AllowedImageTypes.Contains(ct) || AllowedVideoTypes.Contains(ct))
            .WithMessage("Content type must be a valid image or video format");

        RuleFor(x => x.FileContent)
            .NotEmpty()
            .Must(fc => fc.Length <= MaxFileSizeBytes)
            .WithMessage($"File size must not exceed {MaxFileSizeBytes / 1024 / 1024} MB");
    }
}

