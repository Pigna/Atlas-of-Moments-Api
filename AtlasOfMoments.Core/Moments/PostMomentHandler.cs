using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AtlasOfMoments.Core.Services;
using AtlasOfMoments.Database.Context;
using AtlasOfMoments.Database.Enums;
using AtlasOfMoments.Database.Models;
using Mediator;
using Microsoft.EntityFrameworkCore;
using ResultWrapper;

namespace AtlasOfMoments.Core.Moments;

public class PostMomentHandler : IRequestHandler<PostMomentRequest, WrappedResult<PostMomentResponse, PostMomentError>>
{
    private readonly MomentDbContext _dbContext;
    private readonly IActorService _actorService;
    private readonly ITagService _tagService;

    public PostMomentHandler(MomentDbContext dbContext, IActorService actorService, ITagService tagService)
    {
        _dbContext = dbContext;
        _actorService = actorService;
        _tagService = tagService;
    }

    public async ValueTask<WrappedResult<PostMomentResponse, PostMomentError>> Handle(PostMomentRequest request,
        CancellationToken cancellationToken)
    {
        // TODO: Replace CreatedByUserId with authenticated user ID from Auth0 when authentication is implemented

        // Ensure user exists
        var user = await _dbContext.Users.FindAsync([request.CreatedByUserId], cancellationToken)
            .ConfigureAwait(false);
        if (user == null)
        {
            return (PostMomentError.TimelineAccessDenied, "User not found");
        }

        // Validate and get or create timeline
        var timeline = await GetOrCreateTimelineAsync(request.TimelineId, request.CreatedByUserId, cancellationToken)
            .ConfigureAwait(false);
        if (timeline == null)
        {
            return (PostMomentError.TimelineNotFound, "Timeline not found or access denied");
        }

        // Validate MomentType if provided
        if (request.MomentTypeId.HasValue)
        {
            var momentTypeExists = await _dbContext.MomentTypes
                .AnyAsync(mt => mt.Id == request.MomentTypeId.Value, cancellationToken)
                .ConfigureAwait(false);
            if (!momentTypeExists)
            {
                return (PostMomentError.MomentTypeNotFound, "MomentType not found");
            }
        }

        // Ensure all ActorIds exist (create if they don't)
        var validatedActorIds = await _actorService.EnsureActorsExistAsync(
            request.ActorIds.ToList(),
            request.CreatedByUserId,
            cancellationToken)
            .ConfigureAwait(false);

        // Ensure all TagIds exist (create if they don't)
        var validatedTagIds = await _tagService.EnsureTagsExistAsync(
            request.TagIds.ToList(),
            cancellationToken)
            .ConfigureAwait(false);

        // Ensure actor IDs in media exist (create if they don't)
        var allMediaActorIds = request.Media.SelectMany(m => m.TaggedActorIds).Distinct().ToList();
        var validatedMediaActorIds = await _actorService.EnsureActorsExistAsync(
            allMediaActorIds,
            request.CreatedByUserId,
            cancellationToken)
            .ConfigureAwait(false);


        // Begin transaction
        await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken)
            .ConfigureAwait(false);

        try
        {
            var now = DateTime.UtcNow;

            // Create Moment entity
            var moment = new Moment
            {
                Id = Guid.NewGuid(),
                Title = request.Title,
                Description = request.Description,
                DateTime = request.DateTime,
                LocationName = request.LocationName,
                Latitude = request.Latitude,
                Longitude = request.Longitude,
                EndDateTime = request.EndDateTime,
                MomentTypeId = request.MomentTypeId,
                PrivacySetting = Enum.Parse<PrivacySetting>(request.PrivacySetting),
                PersonalHighlights = request.PersonalHighlights,
                IsOriginal = true,
                CreatedByUserId = request.CreatedByUserId,
                CreatedAt = now,
                UpdatedAt = now
            };

            _dbContext.Moments.Add(moment);

            // Create TimelineMoment relationship
            var timelineMoment = new TimelineMoment
            {
                Id = Guid.NewGuid(),
                TimelineId = timeline.Id,
                MomentId = moment.Id,
                AddedAt = now
            };

            _dbContext.TimelineMoments.Add(timelineMoment);

            // Create MomentImage records with actors
            foreach (var mediaRequest in request.Media)
            {
                var momentImage = new MomentImage
                {
                    Id = Guid.NewGuid(),
                    MomentId = moment.Id,
                    MediaUrl = mediaRequest.MediaUrl,
                    MediaType = mediaRequest.MediaType,
                    Title = mediaRequest.Title,
                    Caption = mediaRequest.Caption,
                    DisplayOrder = mediaRequest.DisplayOrder,
                    UploadedAt = now
                };

                _dbContext.MomentImages.Add(momentImage);

                // Create MomentImageActor records for tagged actors - use validated IDs
                var validatedActorIdsForThisMedia = mediaRequest.TaggedActorIds
                    .Where(id => validatedMediaActorIds.Contains(id))
                    .Distinct();

                foreach (var actorId in validatedActorIdsForThisMedia)
                {
                    var momentImageActor = new MomentImageActor
                    {
                        Id = Guid.NewGuid(),
                        MomentImageId = momentImage.Id,
                        ActorId = actorId,
                        AddedAt = now
                    };

                    _dbContext.MomentImageActors.Add(momentImageActor);
                }
            }

            // Create MomentActor records for moment-level participants
            foreach (var actorId in validatedActorIds)
            {
                var momentActor = new MomentActor
                {
                    Id = Guid.NewGuid(),
                    MomentId = moment.Id,
                    ActorId = actorId,
                    Role = MomentActorRole.Participant,
                    AttendanceStatus = AttendanceStatus.Attending,
                    AddedAt = now
                };

                _dbContext.MomentActors.Add(momentActor);
            }

            // Create MomentTag records
            foreach (var tagId in validatedTagIds)
            {
                var momentTag = new MomentTag
                {
                    Id = Guid.NewGuid(),
                    MomentId = moment.Id,
                    TagId = tagId,
                    AddedAt = now
                };

                _dbContext.MomentTags.Add(momentTag);
            }

            await _dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);

            // Reload moment with all relationships
            var savedMoment = await _dbContext.Moments
                .Include(m => m.Images.OrderBy(i => i.DisplayOrder))
                    .ThenInclude(i => i.MomentImageActors)
                    .ThenInclude(mia => mia.Actor)
                .Include(m => m.MomentActors.OrderBy(ma => ma.AddedAt))
                    .ThenInclude(ma => ma.Actor)
                .Include(m => m.MomentTags)
                    .ThenInclude(mt => mt.Tag)
                .Include(m => m.TimelineMoments)
                    .ThenInclude(tm => tm.Timeline)
                .Include(m => m.CreatedByUser)
                .Include(m => m.MomentType)
                .FirstAsync(m => m.Id == moment.Id, cancellationToken)
                .ConfigureAwait(false);

            // Map to ViewModel
            var momentViewModel = MapToViewModel(savedMoment);

            return new PostMomentResponse
            {
                Moment = momentViewModel
            };
        }
        catch (Exception)
        {
            await transaction.RollbackAsync(cancellationToken).ConfigureAwait(false);
            return (PostMomentError.ErrorSavingMoment, "An error occurred while saving the Moment");
        }
    }

    private async Task<Timeline?> GetOrCreateTimelineAsync(Guid timelineId, Guid userId, CancellationToken cancellationToken)
    {
        // Try to find the specified timeline
        var timeline = await _dbContext.Timelines
            .FirstOrDefaultAsync(t => t.Id == timelineId && t.UserId == userId, cancellationToken)
            .ConfigureAwait(false);

        if (timeline != null)
        {
            return timeline;
        }

        // Timeline not found - check if user has any timeline
        var userHasTimeline = await _dbContext.Timelines
            .AnyAsync(t => t.UserId == userId, cancellationToken)
            .ConfigureAwait(false);

        if (userHasTimeline)
        {
            // User has timelines but specified timeline not found or not owned
            return null;
        }

        // User has no timeline - create default timeline with default map
        var defaultMap = await GetOrCreateDefaultMapAsync(userId, cancellationToken).ConfigureAwait(false);

        var now = DateTime.UtcNow;
        var defaultTimeline = new Timeline
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Name = "My Timeline",
            Description = "Default timeline",
            IsPrimary = true,
            PrivacySetting = PrivacySetting.Private,
            CreatedAt = now,
            UpdatedAt = now
        };

        _dbContext.Timelines.Add(defaultTimeline);

        // Link timeline to default map
        var timelineMapComponent = new TimelineMapComponent
        {
            Id = Guid.NewGuid(),
            TimelineId = defaultTimeline.Id,
            MapComponentId = defaultMap.Id,
            AddedAt = now
        };

        _dbContext.TimelineMapComponents.Add(timelineMapComponent);

        await _dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return defaultTimeline;
    }

    private async Task<MapComponent> GetOrCreateDefaultMapAsync(Guid userId, CancellationToken cancellationToken)
    {
        // Check if user has a default map
        var defaultMap = await _dbContext.MapComponents
            .FirstOrDefaultAsync(mc => mc.UserId == userId && mc.Name == "Default Map", cancellationToken)
            .ConfigureAwait(false);

        if (defaultMap != null)
        {
            return defaultMap;
        }

        // Create default map
        var now = DateTime.UtcNow;
        defaultMap = new MapComponent
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Name = "Default Map",
            ComponentType = MapComponentType.World,
            NestingLevel = 0,
            PrivacySetting = PrivacySetting.Private,
            CreatedAt = now,
            UpdatedAt = now
        };

        _dbContext.MapComponents.Add(defaultMap);
        await _dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return defaultMap;
    }

    private static MomentViewModel MapToViewModel(Moment moment)
    {
        return new MomentViewModel
        {
            Id = moment.Id,
            Title = moment.Title,
            DateTime = moment.DateTime,
            Description = moment.Description,
            LocationName = moment.LocationName,
            Latitude = moment.Latitude,
            Longitude = moment.Longitude,
            EndDateTime = moment.EndDateTime,
            PrivacySetting = moment.PrivacySetting.ToString(),
            PersonalHighlights = moment.PersonalHighlights,
            IsOriginal = moment.IsOriginal,
            CreatedByUserId = moment.CreatedByUserId,
            CreatedByUsername = moment.CreatedByUser?.Username ?? "Unknown",
            MomentTypeId = moment.MomentTypeId,
            MomentTypeName = moment.MomentType?.Name,
            OriginalMomentId = moment.OriginalMomentId,
            CreatedAt = moment.CreatedAt,
            UpdatedAt = moment.UpdatedAt,
            Media = moment.Images.Select(i => new MomentMediaViewModel
            {
                Id = i.Id,
                MediaUrl = i.MediaUrl,
                MediaType = i.MediaType,
                Title = i.Title,
                Caption = i.Caption,
                DisplayOrder = i.DisplayOrder,
                UploadedAt = i.UploadedAt,
                TaggedActors = i.MomentImageActors.Select(mia => new ActorViewModel
                {
                    ActorId = mia.Actor!.Id,
                    Name = mia.Actor.Name,
                    UserId = mia.Actor.UserId,
                    ProfilePictureUrl = mia.Actor.ProfilePictureUrl
                }).ToList()
            }).ToList(),
            Actors = moment.MomentActors.Select(ma => new MomentActorViewModel
            {
                Id = ma.Id,
                ActorId = ma.Actor!.Id,
                ActorName = ma.Actor.Name,
                UserId = ma.Actor.UserId,
                ProfilePictureUrl = ma.Actor.ProfilePictureUrl,
                Role = ma.Role.ToString(),
                AttendanceStatus = ma.AttendanceStatus.ToString(),
                AddedAt = ma.AddedAt
            }).ToList(),
            Tags = moment.MomentTags.Select(mt => new TagViewModel
            {
                TagId = mt.Tag!.Id,
                Name = mt.Tag.Name,
                Category = mt.Tag.Category
            }).ToList(),
            TimelineIds = moment.TimelineMoments.Select(tm => tm.TimelineId).ToList()
        };
    }
}
