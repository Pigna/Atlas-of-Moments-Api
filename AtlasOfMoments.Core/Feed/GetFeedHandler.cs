using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AtlasOfMoments.Core.Moments;
using AtlasOfMoments.Database.Context;
using AtlasOfMoments.Database.Enums;
using AtlasOfMoments.Database.Models;
using Mediator;
using Microsoft.EntityFrameworkCore;
using ResultWrapper;
using Sieve.Models;
using Sieve.Services;

namespace AtlasOfMoments.Core.Feed;

public class GetFeedHandler : IRequestHandler<GetFeedRequest, WrappedResult<GetFeedResponse, GetFeedError>>
{
    private readonly MomentDbContext _dbContext;
    private readonly ISieveProcessor _sieveProcessor;

    public GetFeedHandler(MomentDbContext dbContext, ISieveProcessor sieveProcessor)
    {
        _dbContext = dbContext;
        _sieveProcessor = sieveProcessor;
    }

    public async ValueTask<WrappedResult<GetFeedResponse, GetFeedError>> Handle(GetFeedRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            // Find the map component (default to Earth World map if not specified)
            MapComponent? mapComponent;
            if (string.IsNullOrWhiteSpace(request.MapName))
            {
                // Get default World map (prefer "Earth" by name)
                mapComponent = await _dbContext.MapComponents
                    .AsNoTracking()
                    .Where(mc => mc.ComponentType == MapComponentType.World && mc.ParentComponentId == null)
                    .OrderBy(mc => mc.Name == "Earth" ? 0 : 1)
                    .ThenBy(mc => mc.Name)
                    .FirstOrDefaultAsync(cancellationToken)
                    .ConfigureAwait(false);
            }
            else
            {
                // Find map by name
                mapComponent = await _dbContext.MapComponents
                    .AsNoTracking()
                    .FirstOrDefaultAsync(mc => mc.Name == request.MapName, cancellationToken)
                    .ConfigureAwait(false);
            }

            if (mapComponent == null)
            {
                return (GetFeedError.MapNotFound, "Map not found");
            }

            // Get all map component IDs in the hierarchy (current map + all descendants)
            var mapComponentIds = await GetMapComponentHierarchyIds(mapComponent.Id, cancellationToken);

            // Query moments associated with these map components
            var momentsQuery = _dbContext.Moments
                .AsNoTracking()
                .Where(m => m.MomentMapComponents.Any(mmc => mapComponentIds.Contains(mmc.MapComponentId)))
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
                .OrderByDescending(m => m.DateTime);

            // Apply Sieve filters and pagination
            var sieveModel = request.Sieve;

            // Apply defaults if not specified
            sieveModel.Page ??= 1;
            sieveModel.PageSize ??= 20;
            sieveModel.Sorts ??= "-DateTime"; // Default sort by DateTime descending

            var filteredQuery = _sieveProcessor.Apply(sieveModel, momentsQuery, applyPagination: false);
            var totalCount = await filteredQuery.CountAsync(cancellationToken).ConfigureAwait(false);

            var paginatedQuery = _sieveProcessor.Apply(sieveModel, filteredQuery, applyFiltering: false, applySorting: false);
            var moments = await paginatedQuery.ToListAsync(cancellationToken).ConfigureAwait(false);

            // Map to ViewModels
            var momentViewModels = moments.Select(MapToViewModel).ToList();

            var totalPages = (int)Math.Ceiling(totalCount / (double)sieveModel.PageSize.Value);

            return new GetFeedResponse
            {
                Moments = momentViewModels,
                TotalCount = totalCount,
                Page = sieveModel.Page.Value,
                PageSize = sieveModel.PageSize.Value,
                TotalPages = totalPages,
                MapName = mapComponent.Name
            };
        }
        catch (Exception)
        {
            return (GetFeedError.ErrorRetrievingFeed, "An error occurred while retrieving the feed");
        }
    }

    private async Task<List<Guid>> GetMapComponentHierarchyIds(Guid rootMapComponentId, CancellationToken cancellationToken)
    {
        var ids = new List<Guid> { rootMapComponentId };
        var currentLevelIds = new List<Guid> { rootMapComponentId };

        while (currentLevelIds.Count > 0)
        {
            var childIds = await _dbContext.MapComponents
                .AsNoTracking()
                .Where(mc => currentLevelIds.Contains(mc.ParentComponentId!.Value))
                .Select(mc => mc.Id)
                .ToListAsync(cancellationToken)
                .ConfigureAwait(false);

            if (childIds.Count == 0)
                break;

            ids.AddRange(childIds);
            currentLevelIds = childIds;
        }

        return ids;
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

