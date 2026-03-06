using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AtlasOfMoments.Core.Constants;
using AtlasOfMoments.Database.Context;
using AtlasOfMoments.Database.Enums;
using AtlasOfMoments.Database.Models;
using Mediator;
using Microsoft.EntityFrameworkCore;
using ResultWrapper;

namespace AtlasOfMoments.Core.Timelines;

public class PostTimelineHandler : IRequestHandler<PostTimelineRequest, WrappedResult<PostTimelineResponse, PostTimelineError>>
{
    private readonly MomentDbContext _dbContext;

    public PostTimelineHandler(MomentDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async ValueTask<WrappedResult<PostTimelineResponse, PostTimelineError>> Handle(PostTimelineRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return (PostTimelineError.NameRequired, "Name is required");
        }

        // Get or validate MapComponent
        MapComponent? mapComponent;
        if (request.MapComponentId.HasValue)
        {
            mapComponent = await _dbContext.MapComponents
                .AsNoTracking()
                .FirstOrDefaultAsync(mc => mc.Id == request.MapComponentId.Value, cancellationToken);

            if (mapComponent == null)
            {
                return (PostTimelineError.MapComponentNotFound, "Map component not found");
            }

            // Validate that the map component is a World-level component (no parent)
            if (mapComponent.ParentComponentId != null)
            {
                return (PostTimelineError.MapComponentMustBeWorld, "Timeline must be linked to a World-level map component");
            }
        }
        else
        {
            // Get default Earth World map
            mapComponent = await _dbContext.MapComponents
                .AsNoTracking()
                .Where(mc => mc.ComponentType == MapComponentType.World && mc.ParentComponentId == null)
                .OrderBy(mc => mc.Name == "Earth" ? 0 : 1)
                .ThenBy(mc => mc.Name)
                .FirstOrDefaultAsync(cancellationToken);

            if (mapComponent == null)
            {
                return (PostTimelineError.MapComponentNotFound, "No default World map component found");
            }
        }

        // If IsPrimary is true, unset any existing primary timeline for this user and world map
        if (request.IsPrimary)
        {
            await UnsetExistingPrimaryTimeline(AuthConstants.DefaultUserId, mapComponent.Id, cancellationToken);
        }

        var timeline = new Timeline
        {
            Id = Guid.NewGuid(),
            UserId = AuthConstants.DefaultUserId,
            Name = request.Name,
            Description = request.Description,
            IsPrimary = request.IsPrimary,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _dbContext.Timelines.Add(timeline);

        // Create TimelineMapComponent relationship
        var timelineMapComponent = new TimelineMapComponent
        {
            Id = Guid.NewGuid(),
            TimelineId = timeline.Id,
            MapComponentId = mapComponent.Id,
            IsDefaultMap = true,
            AddedAt = DateTime.UtcNow
        };

        _dbContext.TimelineMapComponents.Add(timelineMapComponent);

        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (Exception)
        {
            return (PostTimelineError.ErrorSavingTimeline, "An error occurred while saving the timeline");
        }

        return new PostTimelineResponse
        {
            Timeline = TimelineToViewModel(timeline)
        };
    }

    private async Task UnsetExistingPrimaryTimeline(Guid userId, Guid worldMapComponentId, CancellationToken cancellationToken)
    {
        // Find existing primary timelines for this user linked to the same World map
        var existingPrimaryTimelines = await _dbContext.Timelines
            .Where(t => t.UserId == userId && t.IsPrimary)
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
