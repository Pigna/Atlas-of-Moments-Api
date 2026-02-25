using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace AtlasOfMoments.Core.Services;

public interface ITagService
{
    /// <summary>
    /// Ensures tags exist, creating them if necessary.
    /// </summary>
    /// <param name="tagIds">List of tag IDs that may or may not exist</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of validated tag IDs (all guaranteed to exist)</returns>
    Task<List<Guid>> EnsureTagsExistAsync(List<Guid> tagIds, CancellationToken cancellationToken);

    /// <summary>
    /// Gets or creates a tag by name.
    /// </summary>
    /// <param name="name">Tag name</param>
    /// <param name="category">Optional tag category</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Tag ID</returns>
    Task<Guid> GetOrCreateTagByNameAsync(string name, string? category, CancellationToken cancellationToken);
}

