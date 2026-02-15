using System;
using System.Collections.Generic;
using AtlasOfMoments.Database.Models.Enums;

namespace AtlasOfMoments.Database.Models;

public class MomentType
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public MomentCategory Category { get; set; }

    public ICollection<Moment> Moments { get; set; } = new List<Moment>();
}
