using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AtlasOfMoments.Database.Context;
using AtlasOfMoments.Database.Models;
using Mediator;
using Microsoft.EntityFrameworkCore;
using ResultWrapper;

namespace AtlasOfMoments.Core.Moments;

public class GetMomentHandler : IRequestHandler<GetMomentRequest, WrappedResult<GetMomentResponse, GetMomentError>>
{
    private readonly MomentDbContext _dbContext;

    public GetMomentHandler(MomentDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async ValueTask<WrappedResult<GetMomentResponse, GetMomentError>> Handle(GetMomentRequest request,
        CancellationToken cancellationToken)
    {
        // Get Moment from database with all relationships
        var moment = await _dbContext.Moments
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
            .FirstOrDefaultAsync(e => e.Id == request.Id, cancellationToken)
            .ConfigureAwait(false);

        // Check if Moment exists
        if (moment == null)
        {
            return (GetMomentError.MomentNotFound, "Moment not found");
        }

        // Map to ViewModel
        var momentViewModel = MapToViewModel(moment);

        // Return response with ViewModel
        return new GetMomentResponse
        {
            Moment = momentViewModel
        };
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
