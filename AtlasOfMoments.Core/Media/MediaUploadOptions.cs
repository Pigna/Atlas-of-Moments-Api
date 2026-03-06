using System.Collections.ObjectModel;

namespace AtlasOfMoments.Core.Media;

/// <summary>
/// Configuration options for media file uploads.
/// </summary>
public class MediaUploadOptions
{
    /// <summary>
    /// Base path where media files will be stored.
    /// </summary>
    public static string UploadBasePath => "uploads/media";

    /// <summary>
    /// Maximum file size for images in bytes. Default: 10 MB.
    /// </summary>
    public static long MaxImageSizeBytes => 10 * 1024 * 1024;

    /// <summary>
    /// Maximum file size for videos in bytes. Default: 500 MB.
    /// </summary>
    public static long MaxVideoSizeBytes => 500 * 1024 * 1024;

    /// <summary>
    /// Allowed image MIME types.
    /// </summary>
    public ReadOnlyCollection<string> AllowedImageTypes { get; } =
    [
        "image/jpeg",
        "image/jpg",
        "image/png",
        "image/gif",
        "image/webp",
        "image/avif"
    ];

    /// <summary>
    /// Allowed video MIME types.
    /// </summary>
    public ReadOnlyCollection<string> AllowedVideoTypes { get; } =
    [
        "video/mp4",
        "video/mpeg",
        "video/quicktime",
        "video/webm",
        "video/x-msvideo"
    ];

    /// <summary>
    /// Buffer size for streaming file writes in bytes. Default: 81920 (80 KB).
    /// </summary>
    public int StreamBufferSize { get; set; } = 81920;

    /// <summary>
    /// Whether to organize files in user-specific subfolders.
    /// </summary>
    public static bool UseUserFolders => true;

    /// <summary>
    /// Whether to validate file content (magic numbers) in addition to extensions.
    /// </summary>
    public static bool ValidateFileContent => true;
}


