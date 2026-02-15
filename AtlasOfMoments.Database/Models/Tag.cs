using System;
using System.Collections.Generic;

namespace AtlasOfMoments.Database.Models;

public class Tag
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Category { get; set; }
    public DateTime CreatedAt { get; set; }

    public ICollection<MomentTag> EventTags { get; set; } = new List<MomentTag>();
}
