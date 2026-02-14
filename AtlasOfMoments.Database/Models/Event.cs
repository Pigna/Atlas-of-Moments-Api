using System;

namespace AtlasOfMoments.Database.Models;

public class Event
{
    public Guid Id { get; set; }

    public required string Title { get; set; } = string.Empty;

    public required string Description { get; set; } = string.Empty;

    public required DateTime Date { get; set; }
}
// Validation attributes and other properties can be added as needed.
