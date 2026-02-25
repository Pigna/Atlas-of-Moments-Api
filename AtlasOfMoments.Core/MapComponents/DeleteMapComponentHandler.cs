using System;
using System.Threading;
using System.Threading.Tasks;
using AtlasOfMoments.Database.Context;
using Mediator;
using Microsoft.EntityFrameworkCore;
using ResultWrapper;

namespace AtlasOfMoments.Core.MapComponents;

public class DeleteMapComponentHandler : IRequestHandler<DeleteMapComponentRequest,
    WrappedResult<DeleteMapComponentResponse, DeleteMapComponentError>>
{
    private readonly MomentDbContext _dbContext;

    public DeleteMapComponentHandler(MomentDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async ValueTask<WrappedResult<DeleteMapComponentResponse, DeleteMapComponentError>> Handle(DeleteMapComponentRequest request,
        CancellationToken cancellationToken)
    {
        var mc = await _dbContext.MapComponents.FirstOrDefaultAsync(m => m.Id == request.Id, cancellationToken);
        if (mc == null)
        {
            return (DeleteMapComponentError.MapComponentNotFound, "MapComponent not found");
        }

        _dbContext.MapComponents.Remove(mc);
        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            return (DeleteMapComponentError.ErrorDeletingMapComponent, "An database error occurred while deleting the map component");
        }

        return new DeleteMapComponentResponse
        {
            Success = true,
            DeletedMapComponentId = mc.Id
        };
    }
}
