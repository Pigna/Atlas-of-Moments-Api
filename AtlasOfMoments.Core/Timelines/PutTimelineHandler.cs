using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AtlasOfMoments.Database.Context;
using AtlasOfMoments.Database.Enums;
using AtlasOfMoments.Database.Models;
using Mediator;
using Microsoft.EntityFrameworkCore;
using ResultWrapper;

namespace AtlasOfMoments.Core.Timelines;

public class PutTimelineHandler : IRequestHandler<PutTimelineRequest, WrappedResult<PutTimelineResponse, PutTimelineError>>
{
    private readonly MomentDbContext _dbContext;

    public PutTimelineHandler(MomentDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async ValueTask<WrappedResult<PutTimelineResponse, PutTimelineError>> Handle(PutTimelineRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return (PutTimelineError.NameRequired, "Name is required");
        }

        var timeline = await _dbContext.Timelines
            .Include(t => t.TimelineMapComponents)
            .FirstOrDefaultAsync(t => t.Id == request.Id, cancellationToken);

        if (timeline == null)
        {
            return (PutTimelineError.TimelineNotFound, "Timeline not found");
        }

        // Handle MapComponentId update if provided
        if (request.MapComponentId.HasValue)
        {
            var mapComponent = await _dbContext.MapComponents
                .AsNoTracking()
                .FirstOrDefaultAsync(mc => mc.Id == request.MapComponentId.Value, cancellationToken);

            if (mapComponent == null)
            {
                return (PutTimelineError.MapComponentNotFound, "Map component not found");
            }

            // Validate that the map component is a World-level component (no parent)
            if (mapComponent.ParentComponentId != null)
            {
                return (PutTimelineError.MapComponentMustBeWorld, "Timeline must be linked to a World-level map component");
            }

            // Update or create TimelineMapComponent relationship
            var existingLink = timeline.TimelineMapComponents.FirstOrDefault();
            if (existingLink != null)
            {
                existingLink.MapComponentId = mapComponent.Id;
            }
            else
            {
                var newLink = new TimelineMapComponent
                {
                    Id = Guid.NewGuid(),
                    TimelineId = timeline.Id,
                    MapComponentId = mapComponent.Id,
                    IsDefaultMap = true,
                    AddedAt = DateTime.UtcNow
                };
                _dbContext.TimelineMapComponents.Add(newLink);
            }
        }

        // Get the current World map for this timeline
        var currentWorldMapId = timeline.TimelineMapComponents.FirstOrDefault()?.MapComponentId;
        if (!currentWorldMapId.HasValue && !request.MapComponentId.HasValue)
        {
            // If no map is linked, get default Earth World map
            var defaultMap = await _dbContext.MapComponents
                .AsNoTracking()
                .Where(mc => mc.ComponentType == MapComponentType.World && mc.ParentComponentId == null)
                .OrderBy(mc => mc.Name == "Earth" ? 0 : 1)
                .ThenBy(mc => mc.Name)
                .FirstOrDefaultAsync(cancellationToken);

            if (defaultMap != null)
            {
                currentWorldMapId = defaultMap.Id;
                var newLink = new TimelineMapComponent
                {
                    Id = Guid.NewGuid(),
                    TimelineId = timeline.Id,
                    MapComponentId = defaultMap.Id,
                    IsDefaultMap = true,
                    AddedAt = DateTime.UtcNow
                };
                _dbContext.TimelineMapComponents.Add(newLink);
            }
        }
        else if (request.MapComponentId.HasValue)
        {
            currentWorldMapId = request.MapComponentId.Value;
        }

        // If IsPrimary is being set to true, unset any existing primary timeline for this user and world map
        if (request.IsPrimary && (!timeline.IsPrimary || request.MapComponentId.HasValue))
        {
            if (currentWorldMapId.HasValue)
            {
                await UnsetExistingPrimaryTimeline(timeline.UserId, timeline.Id, currentWorldMapId.Value, cancellationToken);
            }
        }

        timeline.Name = request.Name;
        timeline.Description = request.Description;
        timeline.IsPrimary = request.IsPrimary;
        timeline.UpdatedAt = DateTime.UtcNow;

        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (Exception)
        {
            return (PutTimelineError.ErrorUpdatingTimeline, "An error occurred while updating the timeline");
        }

        return new PutTimelineResponse
        {
            Timeline = TimelineToViewModel(timeline)
        };
    }

    private async Task UnsetExistingPrimaryTimeline(Guid userId, Guid currentTimelineId, Guid worldMapComponentId, CancellationToken cancellationToken)
    {
        // Find existing primary timelines for this user linked to the same World map, excluding current timeline
        var existingPrimaryTimelines = await _dbContext.Timelines
            .Where(t => t.UserId == userId && t.IsPrimary && t.Id != currentTimelineId)
            .Where(t => t.TimelineMapComponents.Any(tmc => tmc.MapComponentId == worldMapComponentId))
            .ToListAsync(cancellationToken);

        foreach (var existingTimeline in existingPrimaryTimelines)
        {
            existingTimeline.IsPrimary = false;
            existingTimeline.UpdatedAt = DateTime.UtcNow;
        }
    }

    private static TimelineViewModel TimelineToViewModel(Timeline timeline)
    {
        return new TimelineViewModel
        {
            TimelineId = timeline.Id,
            UserId = timeline.UserId,
            Name = timeline.Name,
            Description = timeline.Description,
            IsPrimary = timeline.IsPrimary,
            PrivacySetting = timeline.PrivacySetting,
            CreatedAt = timeline.CreatedAt
        };
    }
}
