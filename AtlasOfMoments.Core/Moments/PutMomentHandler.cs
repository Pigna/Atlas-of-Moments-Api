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

public class PutMomentHandler : IRequestHandler<PutMomentRequest, WrappedResult<PutMomentResponse, PutMomentError>>
{
    private readonly MomentDbContext _dbContext;
    private readonly IActorService _actorService;
    private readonly ITagService _tagService;

    public PutMomentHandler(MomentDbContext dbContext, IActorService actorService, ITagService tagService)
    {
        _dbContext = dbContext;
        _actorService = actorService;
        _tagService = tagService;
    }

    public async ValueTask<WrappedResult<PutMomentResponse, PutMomentError>> Handle(PutMomentRequest request,
        CancellationToken cancellationToken)
    {
        // Get existing Moment with relationships
        var moment = await _dbContext.Moments
            .Include(m => m.Images)
                .ThenInclude(i => i.MomentImageActors)
            .Include(m => m.MomentActors)
            .Include(m => m.MomentTags)
            .FirstOrDefaultAsync(e => e.Id == request.Id, cancellationToken)
            .ConfigureAwait(false);

        if (moment == null)
        {
            return (PutMomentError.MomentNotFound, "Moment not found");
        }

        // Validate MomentType if provided
        if (request.MomentTypeId.HasValue)
        {
            var momentTypeExists = await _dbContext.MomentTypes
                .AnyAsync(mt => mt.Id == request.MomentTypeId.Value, cancellationToken)
                .ConfigureAwait(false);
            if (!momentTypeExists)
            {
                return (PutMomentError.MomentTypeNotFound, "MomentType not found");
            }
        }

        // Ensure all ActorIds exist (create if they don't)
        var validatedActorIds = await _actorService.EnsureActorsExistAsync(
            request.ActorIds.ToList(),
            moment.CreatedByUserId,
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
            moment.CreatedByUserId,
            cancellationToken)
            .ConfigureAwait(false);


        await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken)
            .ConfigureAwait(false);

        try
        {
            var now = DateTime.UtcNow;

            // Update Moment properties
            moment.Title = request.Title;
            moment.Description = request.Description;
            moment.DateTime = request.DateTime;
            moment.LocationName = request.LocationName;
            moment.Latitude = request.Latitude;
            moment.Longitude = request.Longitude;
            moment.EndDateTime = request.EndDateTime;
            moment.MomentTypeId = request.MomentTypeId;
            moment.PrivacySetting = Enum.Parse<PrivacySetting>(request.PrivacySetting);
            moment.PersonalHighlights = request.PersonalHighlights;
            moment.UpdatedAt = now;

            // Update Media: Remove old, add new
            _dbContext.MomentImages.RemoveRange(moment.Images);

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

            // Update Actors: Remove old, add new
            _dbContext.MomentActors.RemoveRange(moment.MomentActors);

            foreach (var actorId in validatedActorIds)
            {
                var momentActor = new MomentActor
                {
                    Id = Guid.NewGuid(),
                    MomentId = moment.Id,
                    ActorId = actorId,
                    Role = MomentActorRole.Participant,
                    AttendanceStatus = AttendanceStatus.Attending,
                    AddedAt = now,
                    UpdatedAt = now
                };

                _dbContext.MomentActors.Add(momentActor);
            }

            // Update Tags: Remove old, add new
            _dbContext.MomentTags.RemoveRange(moment.MomentTags);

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
                .AsNoTracking()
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

            return new PutMomentResponse
            {
                Moment = momentViewModel
            };
        }
        catch (Exception)
        {
            await transaction.RollbackAsync(cancellationToken).ConfigureAwait(false);
            return (PutMomentError.ErrorUpdatingMoment, "An error occurred while updating the Moment");
        }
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
