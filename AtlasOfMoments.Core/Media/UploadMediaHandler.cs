using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using AtlasOfMoments.Core.Constants;
using AtlasOfMoments.Database.Context;
using Mediator;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using ResultWrapper;

namespace AtlasOfMoments.Core.Media;

/// <summary>
/// Handler for media file uploads using efficient streaming.
/// </summary>
public class UploadMediaHandler : IRequestHandler<UploadMediaRequest, WrappedResult<UploadMediaResponse, UploadMediaError>>
{
    private readonly MomentDbContext _dbContext;
    private readonly MediaUploadOptions _options;
    private readonly string _uploadBasePath;

    public UploadMediaHandler(MomentDbContext dbContext, IOptions<MediaUploadOptions> options)
    {
        _dbContext = dbContext;
        _options = options.Value;

        _uploadBasePath = Path.IsPathRooted(MediaUploadOptions.UploadBasePath)
            ? MediaUploadOptions.UploadBasePath
            : Path.Combine(Directory.GetCurrentDirectory(), MediaUploadOptions.UploadBasePath);

        // Ensure upload directory exists
        if (!Directory.Exists(_uploadBasePath))
        {
            Directory.CreateDirectory(_uploadBasePath);
        }
    }

    public async ValueTask<WrappedResult<UploadMediaResponse, UploadMediaError>> Handle(
        UploadMediaRequest request,
        CancellationToken cancellationToken)
    {
        // Use static default user ID until authentication is implemented
        var userId = AuthConstants.DefaultUserId;

        // Validate user exists
        var userExists = await _dbContext.Users
            .AnyAsync(u => u.Id == userId, cancellationToken)
            .ConfigureAwait(false);

        if (!userExists)
        {
            return (UploadMediaError.UserNotFound, "User not found");
        }

        // Validate file
        var validationResult = ValidateFile(request);
        if (validationResult != null)
        {
            return validationResult.Value;
        }

        // Upload file
        return await UploadFileAsync(request, userId, cancellationToken).ConfigureAwait(false);
    }

    private static WrappedResult<UploadMediaResponse, UploadMediaError>? ValidateFile(UploadMediaRequest request)
    {
        // Note: Basic validation (size, type, content type) is handled by FluentValidation
        // This method only validates the actual file content (magic numbers)

        if (!MediaUploadOptions.ValidateFileContent)
        {
            return null; // Skip content validation if disabled
        }

        var mediaType = MediaFileValidator.GetMediaTypeCategory(request.ContentType);
        //TODO: Map type to an enum
        if (mediaType == null)
        {
            return (UploadMediaError.InvalidFileType, "Invalid file type");
        }

        using var stream = new MemoryStream(request.FileContent);
        var isValid = mediaType == "Image"
            ? MediaFileValidator.IsValidImage(stream, request.ContentType)
            : MediaFileValidator.IsValidVideo(stream, request.ContentType);

        if (!isValid)
        {
            return (UploadMediaError.InvalidFileType, "File content does not match declared content type");
        }

        return null;
    }

    private async ValueTask<WrappedResult<UploadMediaResponse, UploadMediaError>> UploadFileAsync(
        UploadMediaRequest request,
        Guid userId,
        CancellationToken cancellationToken)
    {
        var mediaType = MediaFileValidator.GetMediaTypeCategory(request.ContentType)!;

        try
        {
            // Sanitize filename and generate unique filename
            var extension = Path.GetExtension(request.FileName).ToLowerInvariant();
            var uniqueFileName = $"{Guid.NewGuid()}{extension}";

            // Determine upload folder
            var uploadFolder = MediaUploadOptions.UseUserFolders
                ? Path.Combine(_uploadBasePath, userId.ToString())
                : _uploadBasePath;

            // Ensure folder exists
            if (!Directory.Exists(uploadFolder))
            {
                Directory.CreateDirectory(uploadFolder);
            }

            var filePath = Path.Combine(uploadFolder, uniqueFileName);

            // Write file to disk
            await File.WriteAllBytesAsync(filePath, request.FileContent, cancellationToken)
                .ConfigureAwait(false);

            // Generate relative URL
            var mediaUrl = MediaUploadOptions.UseUserFolders
                ? $"/uploads/media/{userId}/{uniqueFileName}"
                : $"/uploads/media/{uniqueFileName}";

            return new UploadMediaResponse
            {
                MediaUrl = mediaUrl,
                MediaType = mediaType
            };
        }
        catch (IOException ex)
        {
            return (UploadMediaError.UploadFailed, $"Failed to save file: {ex.Message}");
        }
        catch (UnauthorizedAccessException)
        {
            return (UploadMediaError.UploadFailed, "Insufficient permissions to save file");
        }
        catch (Exception ex)
        {
            return (UploadMediaError.UploadFailed, $"Unexpected error during upload: {ex.Message}");
        }
    }
}

