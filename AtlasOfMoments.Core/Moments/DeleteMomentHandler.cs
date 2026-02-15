using System;
using System.Threading;
using System.Threading.Tasks;
using AtlasOfMoments.Database.Context;
using Mediator;
using Microsoft.EntityFrameworkCore;
using ResultWrapper;

namespace AtlasOfMoments.Core.Moments;

public class DeleteMomentHandler : IRequestHandler<DeleteMomentRequest, WrappedResult<DeleteMomentResponse, DeleteMomentError>>
{
    private readonly MomentDbContext _momentDatabaseContext;

    public DeleteMomentHandler(MomentDbContext momentDatabaseContext)
    {
        _momentDatabaseContext = momentDatabaseContext;
    }

    public async ValueTask<WrappedResult<DeleteMomentResponse, DeleteMomentError>> Handle(DeleteMomentRequest request,
        CancellationToken cancellationToken)
    {
        // Get existing moment (entity stored in Moments DbSet)
        var momentEntity = await _momentDatabaseContext.Moments
            .FirstOrDefaultAsync(e => e.Id == request.Id, cancellationToken);

        if (momentEntity == null)
        {
            return (DeleteMomentError.MomentNotFound, "Moment not found");
        }

        // Remove moment
        _momentDatabaseContext.Moments.Remove(momentEntity);

        // Save changes
        try
        {
            await _momentDatabaseContext.SaveChangesAsync(cancellationToken);
        }
        catch (Exception)
        {
            return (DeleteMomentError.ErrorDeletingMoment, "An error occurred while deleting the moment");
        }

        // Return successful response
        return new DeleteMomentResponse
        {
            Success = true,
            DeletedMomentId = momentEntity.Id
        };
    }
}
