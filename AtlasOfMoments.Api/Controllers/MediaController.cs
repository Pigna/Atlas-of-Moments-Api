using System;
using System.Net.Mime;
using System.Threading;
using System.Threading.Tasks;
using AtlasOfMoments.Core.Media;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace AtlasOfMoments.Api.Controllers;

/// <summary>
/// Controller for managing media uploads in the Atlas of Moments application. Provides an endpoint for uploading media files (images and videos) associated with moments.
/// </summary>
[Authorize]
[ApiController]
[Route("[controller]")]
[Consumes(MediaTypeNames.Application.Json)]
[Produces(MediaTypeNames.Application.Json)]
public sealed class MediaController : ControllerBase
{
    private readonly IMediator _mediator;

    /// <summary>
    /// Initializes a new instance of the <see cref="MediaController"/> class.
    /// </summary>
    /// <param name="mediator">The mediator for handling requests</param>
    public MediaController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Uploads media (image or video).
    /// </summary>
    /// <param name="file">The media file to upload</param>
    /// <param name="cancellationToken"></param>
    /// <returns>The uploaded media URL and type</returns>
    /// <br/><br/><see cref="UploadMediaHandler"/>
    [HttpPost("upload")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(524_288_000)] // 500 MB limit
    [RequestFormLimits(MultipartBodyLengthLimit = 524_288_000)]
    public async Task<Results<Ok<UploadMediaResponse>, BadRequest<string>>> UploadAsync(
        [FromForm] IFormFile file,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(file);

        if (file.Length == 0)
        {
            return TypedResults.BadRequest("File is required.");
        }

        // Read file content into memory
        // Note: For very large files (>100MB), consider using streaming approach
        byte[] fileContent;
        await using (var memoryStream = new System.IO.MemoryStream())
        {
            await file.OpenReadStream().CopyToAsync(memoryStream, cancellationToken).ConfigureAwait(false);
            fileContent = memoryStream.ToArray();
        }

        var request = new UploadMediaRequest
        {
            FileName = file.FileName,
            ContentType = file.ContentType,
            FileContent = fileContent
        };

        var result = await _mediator.Send(request, cancellationToken).ConfigureAwait(false);

        return result.Match<Results<Ok<UploadMediaResponse>, BadRequest<string>>>(
            success => TypedResults.Ok(success),
            error => error switch
            {
                UploadMediaError.InvalidFileType => TypedResults.BadRequest(result.ErrorMessage),
                UploadMediaError.FileTooLarge => TypedResults.BadRequest(result.ErrorMessage),
                UploadMediaError.UploadFailed => TypedResults.BadRequest(result.ErrorMessage),
                UploadMediaError.UserNotFound => TypedResults.BadRequest(result.ErrorMessage),
                var _ => throw new ArgumentOutOfRangeException(nameof(error), error, null)
            }
        );
    }
}

