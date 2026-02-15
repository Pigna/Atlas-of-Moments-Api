using System;
using System.ComponentModel.DataAnnotations;

namespace AtlasOfMoments.Database.Models;

public class MomentImage
{
    public Guid Id { get; set; }

    [Required]
    public Guid MomentId { get; set; }

    [Required]
    [Url]
    [MaxLength(500)]
    public string ImageUrl { get; set; } = string.Empty;

    [MaxLength(4000)]
    public string? Caption { get; set; }

    [Range(0, int.MaxValue)]
    public int DisplayOrder { get; set; }

    public DateTime UploadedAt { get; set; }

    public Moment? Moment { get; set; }
}
