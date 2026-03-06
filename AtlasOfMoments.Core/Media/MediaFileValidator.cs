using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace AtlasOfMoments.Core.Media;

/// <summary>
/// Utility class for validating media file types based on file signatures (magic numbers).
/// </summary>
public static class MediaFileValidator
{
    // File signatures (magic numbers) for common image formats
    private static readonly Dictionary<string, List<byte[]>> ImageSignatures = new()
    {
        {
            "image/jpeg", new List<byte[]>
            {
                new byte[] { 0xFF, 0xD8, 0xFF, 0xE0 }, // JPEG with JFIF
                new byte[] { 0xFF, 0xD8, 0xFF, 0xE1 }, // JPEG with EXIF
                new byte[] { 0xFF, 0xD8, 0xFF, 0xE2 }, // JPEG/Canon
                new byte[] { 0xFF, 0xD8, 0xFF, 0xE8 }  // JPEG/SPIFF
            }
        },
        {
            "image/png", new List<byte[]>
            {
                new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A }
            }
        },
        {
            "image/gif", new List<byte[]>
            {
                new byte[] { 0x47, 0x49, 0x46, 0x38, 0x37, 0x61 }, // GIF87a
                new byte[] { 0x47, 0x49, 0x46, 0x38, 0x39, 0x61 }  // GIF89a
            }
        },
        {
            "image/webp", new List<byte[]>
            {
                new byte[] { 0x52, 0x49, 0x46, 0x46 } // RIFF (check for WEBP at offset 8)
            }
        }
    };

    // File signatures for common video formats
    private static readonly Dictionary<string, List<byte[]>> VideoSignatures = new()
    {
        {
            "video/mp4", new List<byte[]>
            {
                new byte[] { 0x00, 0x00, 0x00, 0x18, 0x66, 0x74, 0x79, 0x70 }, // ftyp
                new byte[] { 0x00, 0x00, 0x00, 0x1C, 0x66, 0x74, 0x79, 0x70 },
                new byte[] { 0x00, 0x00, 0x00, 0x20, 0x66, 0x74, 0x79, 0x70 }
            }
        },
        {
            "video/quicktime", new List<byte[]>
            {
                new byte[] { 0x00, 0x00, 0x00, 0x14, 0x66, 0x74, 0x79, 0x70, 0x71, 0x74 } // ftypqt
            }
        },
        {
            "video/webm", new List<byte[]>
            {
                new byte[] { 0x1A, 0x45, 0xDF, 0xA3 } // EBML header
            }
        },
        {
            "video/x-msvideo", new List<byte[]>
            {
                new byte[] { 0x52, 0x49, 0x46, 0x46 } // RIFF (AVI)
            }
        }
    };

    /// <summary>
    /// Validates if a stream contains a valid image based on file signature.
    /// </summary>
    /// <param name="stream">The file stream to validate.</param>
    /// <param name="contentType">The expected content type.</param>
    /// <returns>True if the file signature matches the content type.</returns>
    public static bool IsValidImage(Stream stream, string contentType)
    {
        return IsValidMediaType(stream, contentType, ImageSignatures);
    }

    /// <summary>
    /// Validates if a stream contains a valid video based on file signature.
    /// </summary>
    /// <param name="stream">The file stream to validate.</param>
    /// <param name="contentType">The expected content type.</param>
    /// <returns>True if the file signature matches the content type.</returns>
    public static bool IsValidVideo(Stream stream, string contentType)
    {
        return IsValidMediaType(stream, contentType, VideoSignatures);
    }

    private static bool IsValidMediaType(Stream stream, string contentType, Dictionary<string, List<byte[]>> signatures)
    {
        if (!stream.CanRead || stream.Length == 0)
        {
            return false;
        }

        // Normalize content type
        contentType = contentType.ToLowerInvariant();

        // Special handling for JPEG aliases
        if (contentType == "image/jpg")
        {
            contentType = "image/jpeg";
        }

        if (!signatures.TryGetValue(contentType, out var validSignatures))
        {
            return false;
        }

        var headerSize = validSignatures.Max(s => s.Length);

        // Read file header
        var header = new byte[Math.Min(headerSize, (int)stream.Length)];
        var originalPosition = stream.Position;
        stream.Position = 0;

        var bytesRead = stream.Read(header, 0, header.Length);
        stream.Position = originalPosition; // Reset position

        if (bytesRead == 0)
        {
            return false;
        }

        // Check if any signature matches
        return CheckSignatureMatch(header, bytesRead, validSignatures, contentType);
    }

    private static bool CheckSignatureMatch(byte[] header, int bytesRead, List<byte[]> validSignatures, string contentType)
    {
        foreach (var signature in validSignatures)
        {
            if (signature.Length > bytesRead)
            {
                continue;
            }

            if (SignatureMatches(header, signature))
            {
                // Special validation for WebP (need to check WEBP marker at offset 8)
                if (contentType == "image/webp")
                {
                    return bytesRead >= 12 &&
                           header[8] == 0x57 && header[9] == 0x45 &&
                           header[10] == 0x42 && header[11] == 0x50; // "WEBP"
                }

                return true;
            }
        }

        return false;
    }

    private static bool SignatureMatches(byte[] header, byte[] signature)
    {
        for (var i = 0; i < signature.Length; i++)
        {
            if (header[i] != signature[i])
            {
                return false;
            }
        }
        return true;
    }

    /// <summary>
    /// Gets the appropriate media type category (Image or Video) from content type.
    /// </summary>
    public static string? GetMediaTypeCategory(string contentType)
    {
        var normalized = contentType.ToLowerInvariant();

        if (ImageSignatures.ContainsKey(normalized) || normalized == "image/jpg")
        {
            return "Image";
        }

        if (VideoSignatures.ContainsKey(normalized))
        {
            return "Video";
        }

        return null;
    }
}


