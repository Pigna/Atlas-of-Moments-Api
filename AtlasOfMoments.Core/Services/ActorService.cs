using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AtlasOfMoments.Database.Context;
using AtlasOfMoments.Database.Models;
using Microsoft.EntityFrameworkCore;

namespace AtlasOfMoments.Core.Services;

public class ActorService : IActorService
{
    private readonly MomentDbContext _dbContext;

    public ActorService(MomentDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<Guid>> EnsureActorsExistAsync(List<Guid> actorIds, Guid userId, CancellationToken cancellationToken)
    {
        if (actorIds == null || actorIds.Count == 0)
        {
            return [];
        }

        var distinctActorIds = actorIds.Distinct().ToList();

        // Check which actors exist
        var existingActorIds = await _dbContext.Actors
            .Where(a => distinctActorIds.Contains(a.Id))
            .Select(a => a.Id)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        // Create missing actors (actors that don't exist will be created with default name)
        var missingActorIds = distinctActorIds.Except(existingActorIds).ToList();

        if (missingActorIds.Count > 0)
        {
            var now = DateTime.UtcNow;
            foreach (var actorId in missingActorIds)
            {
                var newActor = new Actor
                {
                    Id = actorId,
                    UserId = userId,
                    Name = $"Actor {actorId:N}".Substring(0, 20), // Placeholder name
                    CreatedAt = now,
                    UpdatedAt = now
                };

                _dbContext.Actors.Add(newActor);
            }

            await _dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        return distinctActorIds;
    }

    public async Task<Guid> GetOrCreateActorByNameAsync(string name, Guid userId, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Actor name cannot be empty", nameof(name));
        }

        // Check if actor exists by name for this user
        var existingActor = await _dbContext.Actors
            .FirstOrDefaultAsync(a => a.Name == name && a.UserId == userId, cancellationToken)
            .ConfigureAwait(false);

        if (existingActor != null)
        {
            return existingActor.Id;
        }

        // Create new actor
        var now = DateTime.UtcNow;
        var newActor = new Actor
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Name = name,
            CreatedAt = now,
            UpdatedAt = now
        };

        _dbContext.Actors.Add(newActor);
        await _dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return newActor.Id;
    }
}

