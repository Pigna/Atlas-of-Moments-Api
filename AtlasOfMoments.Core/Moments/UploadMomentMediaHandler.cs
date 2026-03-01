using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using AtlasOfMoments.Core.Constants;
using AtlasOfMoments.Database.Context;
using Mediator;
using Microsoft.EntityFrameworkCore;
using ResultWrapper;

namespace AtlasOfMoments.Core.Moments;

public class UploadMomentMediaHandler : IRequestHandler<UploadMomentMediaRequest, WrappedResult<UploadMomentMediaResponse, UploadMomentMediaError>>
{
    private readonly MomentDbContext _dbContext;
    private readonly string _uploadBasePath;

    private static readonly string[] ImageExtensions = [".jpg", ".jpeg", ".png", ".gif", ".webp"];
    private static readonly string[] VideoExtensions = [".mp4", ".mpeg", ".mov", ".webm"];

    public UploadMomentMediaHandler(MomentDbContext dbContext)
    {
        _dbContext = dbContext;
        // TODO: Make this configurable via appsettings
        _uploadBasePath = Path.Combine(Directory.GetCurrentDirectory(), "uploads", "media");

        // Ensure upload directory exists
        if (!Directory.Exists(_uploadBasePath))
        {
            Directory.CreateDirectory(_uploadBasePath);
        }
    }

    public async ValueTask<WrappedResult<UploadMomentMediaResponse, UploadMomentMediaError>> Handle(
        UploadMomentMediaRequest request,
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
            return (UploadMomentMediaError.UserNotFound, "User not found");
        }

        // Determine media type
        var extension = Path.GetExtension(request.FileName).ToLowerInvariant();
        string mediaType;

        if (ImageExtensions.Contains(extension))
        {
            mediaType = "Image";
        }
        else if (VideoExtensions.Contains(extension))
        {
            mediaType = "Video";
        }
        else
        {
            return (UploadMomentMediaError.InvalidFileType, "Invalid file type");
        }

        try
        {
            // Generate unique filename
            var uniqueFileName = $"{Guid.NewGuid()}{extension}";
            var userFolder = Path.Combine(_uploadBasePath, userId.ToString());

            // Ensure user folder exists
            if (!Directory.Exists(userFolder))
            {
                Directory.CreateDirectory(userFolder);
            }

            var filePath = Path.Combine(userFolder, uniqueFileName);

            // Save file to disk
            await File.WriteAllBytesAsync(filePath, request.FileContent, cancellationToken)
                .ConfigureAwait(false);

            // Generate relative URL (can be served by the API)
            var mediaUrl = $"/uploads/media/{userId}/{uniqueFileName}";

            return new UploadMomentMediaResponse
            {
                MediaUrl = mediaUrl,
                MediaType = mediaType
            };
        }
        catch (Exception)
        {
            return (UploadMomentMediaError.UploadFailed, "Failed to upload file");
        }
    }
}

