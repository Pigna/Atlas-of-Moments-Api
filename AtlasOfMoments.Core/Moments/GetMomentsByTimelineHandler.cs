using System.Collections.ObjectModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AtlasOfMoments.Database.Context;
using AtlasOfMoments.Database.Models;
using Mediator;
using Microsoft.EntityFrameworkCore;
using ResultWrapper;

namespace AtlasOfMoments.Core.Moments;

public class GetMomentsByTimelineHandler : IRequestHandler<GetMomentsByTimelineRequest, WrappedResult<GetMomentsByTimelineResponse, GetMomentsByTimelineError>>
{
    private readonly MomentDbContext _dbContext;

    public GetMomentsByTimelineHandler(MomentDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async ValueTask<WrappedResult<GetMomentsByTimelineResponse, GetMomentsByTimelineError>> Handle(
        GetMomentsByTimelineRequest request,
        CancellationToken cancellationToken)
    {
        // Check if timeline exists
        var timelineExists = await _dbContext.Timelines
            .AnyAsync(t => t.Id == request.TimelineId, cancellationToken)
            .ConfigureAwait(false);

        if (!timelineExists)
        {
            return (GetMomentsByTimelineError.TimelineNotFound, "Timeline not found");
        }

        try
        {
            // Get moments for the timeline with all relationships
            var moments = await _dbContext.Moments
                .AsNoTracking()
                .Where(m => m.TimelineMoments.Any(tm => tm.TimelineId == request.TimelineId))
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
                .OrderByDescending(m => m.DateTime)
                .ToListAsync(cancellationToken)
                .ConfigureAwait(false);

            // Map to ViewModel
            var momentViewModels = new Collection<MomentViewModel>(moments.ConvertAll(MapToViewModel));

            return new GetMomentsByTimelineResponse
            {
                Moments = momentViewModels
            };
        }
        catch
        {
            return (GetMomentsByTimelineError.ErrorRetrievingMoments, "An error occurred while retrieving moments");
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

