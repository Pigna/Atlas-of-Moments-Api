using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AtlasOfMoments.Database.Context;
using AtlasOfMoments.Database.Enums;
using AtlasOfMoments.Database.Models;
using Mediator;
using Microsoft.EntityFrameworkCore;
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

            // Create default timeline with Earth map for the new user
            await CreateDefaultTimelineAsync(user.Id, cancellationToken);
        }
        catch (Exception)
        {
            return (PostUserError.ErrorSavingUser, "An error occurred while saving the user");
        }

        return new PostUserResponse
        {
            User = MapToViewModel(user)
        };
    }

    private async Task CreateDefaultTimelineAsync(Guid userId, CancellationToken cancellationToken)
    {
        // Get the default Earth World map
        var earthMap = await _dbContext.MapComponents
            .AsNoTracking()
            .Where(mc => mc.ComponentType == MapComponentType.World && mc.ParentComponentId == null)
            .OrderBy(mc => mc.Name == "Earth" ? 0 : 1)
            .ThenBy(mc => mc.Name)
            .FirstOrDefaultAsync(cancellationToken)
            .ConfigureAwait(false);

        if (earthMap == null)
        {
            // No default map found, skip timeline creation
            return;
        }

        // Create default timeline for the user
        var now = DateTime.UtcNow;
        var defaultTimeline = new Timeline
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Name = "My Timeline",
            Description = "Default timeline",
            IsPrimary = true,
            PrivacySetting = PrivacySetting.Private,
            CreatedAt = now,
            UpdatedAt = now
        };

        _dbContext.Timelines.Add(defaultTimeline);

        // Link timeline to Earth map
        var timelineMapComponent = new TimelineMapComponent
        {
            Id = Guid.NewGuid(),
            TimelineId = defaultTimeline.Id,
            MapComponentId = earthMap.Id,
            IsDefaultMap = true,
            AddedAt = now
        };

        _dbContext.TimelineMapComponents.Add(timelineMapComponent);

        await _dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private static UserViewModel MapToViewModel(User user)
    {
        return new UserViewModel
        {
            UserId = user.Id,
            Username = user.Username,
            Email = user.Email,
            OAuthProvider = user.OAuthProvider,
            ProfilePictureUrl = user.ProfilePictureUrl,
            CreatedAt = user.CreatedAt
        };
    }
}
