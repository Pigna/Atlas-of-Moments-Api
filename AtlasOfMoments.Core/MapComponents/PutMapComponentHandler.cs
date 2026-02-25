using System;
using System.Threading;
using System.Threading.Tasks;
using AtlasOfMoments.Database.Context;
using Mediator;
using Microsoft.EntityFrameworkCore;
using ResultWrapper;

namespace AtlasOfMoments.Core.MapComponents;

public class PutMapComponentHandler : IRequestHandler<PutMapComponentRequest, WrappedResult<PutMapComponentResponse, PutMapComponentError>>
{
    private readonly MomentDbContext _dbContext;

    public PutMapComponentHandler(MomentDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async ValueTask<WrappedResult<PutMapComponentResponse, PutMapComponentError>> Handle(PutMapComponentRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return (PutMapComponentError.NameRequired, "Name is required");
        }

        var mc = await _dbContext.MapComponents.FirstOrDefaultAsync(m => m.Id == request.Id, cancellationToken);

        if (mc == null)
        {
            return (PutMapComponentError.MapComponentNotFound, "MapComponent not found");
        }

        mc.Name = request.Name;
        mc.MapType = request.MapType;
        mc.NestingLevel = request.NestingLevel;
        mc.UpdatedAt = DateTime.UtcNow;

        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (Exception)
        {
            return (PutMapComponentError.ErrorUpdatingMapComponent, "An error occurred while updating the map component");
        }

        return new PutMapComponentResponse
        {
            MapComponent = new MapComponentViewModel
            {
                MapComponentId = mc.Id,
                UserId = mc.UserId,
                Name = mc.Name,
                MapType = mc.MapType,
                NestingLevel = mc.NestingLevel,
                CreatedAt = mc.CreatedAt
            }
        };
    }
}
