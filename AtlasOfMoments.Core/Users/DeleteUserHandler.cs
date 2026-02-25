using System;
using System.Threading;
using System.Threading.Tasks;
using AtlasOfMoments.Database.Context;
using Mediator;
using Microsoft.EntityFrameworkCore;
using ResultWrapper;

namespace AtlasOfMoments.Core.Users;

public class DeleteUserHandler : IRequestHandler<DeleteUserRequest, WrappedResult<DeleteUserResponse, DeleteUserError>>
{
    private readonly MomentDbContext _dbContext;

    public DeleteUserHandler(MomentDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async ValueTask<WrappedResult<DeleteUserResponse, DeleteUserError>> Handle(DeleteUserRequest request,
        CancellationToken cancellationToken)
    {
        var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Id == request.Id, cancellationToken);
        if (user == null)
        {
            return (DeleteUserError.UserNotFound, "User not found");
        }

        _dbContext.Users.Remove(user);
        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (Exception)
        {
            return (DeleteUserError.ErrorDeletingUser, "An error occurred while deleting the user");
        }

        return new DeleteUserResponse
        {
            Success = true,
            DeletedUserId = user.Id
        };
    }
}
