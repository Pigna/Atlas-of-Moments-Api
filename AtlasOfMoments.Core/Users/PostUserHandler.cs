using System;
using System.Threading;
using System.Threading.Tasks;
using AtlasOfMoments.Database.Context;
using AtlasOfMoments.Database.Models;
using Mediator;
using ResultWrapper;

namespace AtlasOfMoments.Core.Users;

public class PostUserHandler : IRequestHandler<PostUserRequest, WrappedResult<PostUserResponse, PostUserError>>
{
    private readonly MomentDbContext _dbContext;

    public PostUserHandler(MomentDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async ValueTask<WrappedResult<PostUserResponse, PostUserError>> Handle(PostUserRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Username))
        {
            return (PostUserError.UsernameRequired, "Username is required");
        }

        if (string.IsNullOrWhiteSpace(request.Email))
        {
            return (PostUserError.EmailRequired, "Email is required");
        }

        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = request.Username,
            Email = request.Email,
            OAuthProvider = request.OAuthProvider,
            OAuthProviderId = request.OAuthProviderId,
            ProfilePictureUrl = request.ProfilePictureUrl,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _dbContext.Users.Add(user);

        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (Exception)
        {
            return (PostUserError.ErrorSavingUser, "An error occurred while saving the user");
        }

        return new PostUserResponse
        {
            User = new UserViewModel
            {
                UserId = user.Id,
                Username = user.Username,
                Email = user.Email,
                OAuthProvider = user.OAuthProvider,
                ProfilePictureUrl = user.ProfilePictureUrl,
                CreatedAt = user.CreatedAt
            }
        };
    }
}
