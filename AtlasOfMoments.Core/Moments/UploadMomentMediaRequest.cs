using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Runtime.Serialization;
using AtlasOfMoments.Core.Media;
using FluentValidation;
using Mediator;
using Microsoft.Extensions.Options;
using ResultWrapper;

namespace AtlasOfMoments.Core.Moments;

[DataContract]
public record UploadMomentMediaRequest : IRequest<WrappedResult<UploadMomentMediaResponse, UploadMomentMediaError>>
{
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
    public UploadMomentMediaRequestValidator(IOptions<MediaUploadOptions> options)
    {
        var config = options.Value;

        RuleFor(x => x.FileName)
            .NotEmpty()
            .MaximumLength(255);

        RuleFor(x => x.ContentType)
            .NotEmpty()
            .Must(ct => Array.Exists(config.AllowedImageTypes.ToArray(), t => t == ct) ||
                Array.Exists(config.AllowedVideoTypes.ToArray(), t => t == ct))
            .WithMessage("Content type must be a valid image or video format");

        RuleFor(x => x.FileContent)
            .NotEmpty()
            .Must(fc => fc.Length <= Math.Max(MediaUploadOptions.MaxImageSizeBytes, MediaUploadOptions.MaxVideoSizeBytes))
            .WithMessage("File size must not exceed the maximum allowed size");
    }
}
