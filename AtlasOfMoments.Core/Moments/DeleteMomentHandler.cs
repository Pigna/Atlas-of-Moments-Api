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
    private readonly MomentDbContext _dbContext;

    public DeleteMomentHandler(MomentDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async ValueTask<WrappedResult<DeleteMomentResponse, DeleteMomentError>> Handle(DeleteMomentRequest request,
        CancellationToken cancellationToken)
    {
        // Get existing moment (entity stored in Moments DbSet)
        var momentEntity = await _dbContext.Moments
            .FirstOrDefaultAsync(e => e.Id == request.Id, cancellationToken);

        if (momentEntity == null)
        {
            return (DeleteMomentError.MomentNotFound, "Moment not found");
        }

        // Remove moment
        _dbContext.Moments.Remove(momentEntity);

        // Save changes
        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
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
