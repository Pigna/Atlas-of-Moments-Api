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
    private readonly MomentDbContext _db;

    public DeleteUserHandler(MomentDbContext db)
    {
        _db = db;
    }

    public async ValueTask<WrappedResult<DeleteUserResponse, DeleteUserError>> Handle(DeleteUserRequest request,
        CancellationToken cancellationToken)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == request.Id, cancellationToken);
        if (user == null)
        {
            return (DeleteUserError.UserNotFound, "User not found");
        }

        _db.Users.Remove(user);
        try
        {
            await _db.SaveChangesAsync(cancellationToken);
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
