using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using AtlasOfMoments.Database.Models;

namespace AtlasOfMoments.Core.Services;

public interface IActorService
{
    /// <summary>
    /// Ensures actors exist, creating them if necessary.
    /// </summary>
    /// <param name="actorIds">List of actor IDs that may or may not exist</param>
    /// <param name="userId">User ID for creating new actors</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of validated actor IDs (all guaranteed to exist)</returns>
    Task<List<Guid>> EnsureActorsExistAsync(List<Guid> actorIds, Guid userId, CancellationToken cancellationToken);

    /// <summary>
    /// Gets or creates an actor by name.
    /// </summary>
    /// <param name="name">Actor name</param>
    /// <param name="userId">User ID for creating new actor</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Actor ID</returns>
    Task<Guid> GetOrCreateActorByNameAsync(string name, Guid userId, CancellationToken cancellationToken);
}

