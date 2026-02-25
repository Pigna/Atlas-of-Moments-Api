using System;
using System.Threading;
using System.Threading.Tasks;
using AtlasOfMoments.Database.Context;
using AtlasOfMoments.Database.Models;
using Mediator;
using ResultWrapper;

namespace AtlasOfMoments.Core.MapComponents;

public class PostMapComponentHandler : IRequestHandler<PostMapComponentRequest,
    WrappedResult<PostMapComponentResponse, PostMapComponentError>>
{
    private readonly MomentDbContext _dbContext;

    public PostMapComponentHandler(MomentDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async ValueTask<WrappedResult<PostMapComponentResponse, PostMapComponentError>> Handle(PostMapComponentRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return (PostMapComponentError.NameRequired, "Name is required");
        }

        if (request.UserId == Guid.Empty)
        {
            return (PostMapComponentError.UserIdRequired, "UserId is required");
        }

        var mapComponent = new MapComponent
        {
            Id = Guid.NewGuid(),
            UserId = request.UserId,
            Name = request.Name,
            MapType = request.MapType,
            NestingLevel = request.NestingLevel,
            ParentComponentId = request.ParentComponentId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _dbContext.MapComponents.Add(mapComponent);
        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (Exception)
        {
            return (PostMapComponentError.ErrorSavingMapComponent, "An error occurred while saving the map component");
        }

        return new PostMapComponentResponse
        {
            MapComponent = new MapComponentViewModel
            {
                MapComponentId = mapComponent.Id,
                UserId = mapComponent.UserId,
                Name = mapComponent.Name,
                MapType = mapComponent.MapType,
                NestingLevel = mapComponent.NestingLevel,
                CreatedAt = mapComponent.CreatedAt
            }
        };
    }
}
