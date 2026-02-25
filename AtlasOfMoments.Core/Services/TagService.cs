using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AtlasOfMoments.Database.Context;
using AtlasOfMoments.Database.Models;
using Microsoft.EntityFrameworkCore;

namespace AtlasOfMoments.Core.Services;

public class TagService : ITagService
{
    private readonly MomentDbContext _dbContext;

    public TagService(MomentDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<Guid>> EnsureTagsExistAsync(List<Guid> tagIds, CancellationToken cancellationToken)
    {
        if (tagIds == null || tagIds.Count == 0)
        {
            return [];
        }

        var distinctTagIds = tagIds.Distinct().ToList();

        // Check which tags exist
        var existingTagIds = await _dbContext.Tags
            .Where(t => distinctTagIds.Contains(t.Id))
            .Select(t => t.Id)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        // Create missing tags (tags that don't exist will be created with default name)
        var missingTagIds = distinctTagIds.Except(existingTagIds).ToList();

        if (missingTagIds.Count > 0)
        {
            var now = DateTime.UtcNow;
            foreach (var tagId in missingTagIds)
            {
                var newTag = new Tag
                {
                    Id = tagId,
                    Name = $"Tag {tagId:N}".Substring(0, 20), // Placeholder name
                    CreatedAt = now
                };

                _dbContext.Tags.Add(newTag);
            }

            await _dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        return distinctTagIds;
    }

    public async Task<Guid> GetOrCreateTagByNameAsync(string name, string? category, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Tag name cannot be empty", nameof(name));
        }

        // Check if tag exists by name and category
        var existingTag = await _dbContext.Tags
            .FirstOrDefaultAsync(t => t.Name == name && t.Category == category, cancellationToken)
            .ConfigureAwait(false);

        if (existingTag != null)
        {
            return existingTag.Id;
        }

        // Create new tag
        var newTag = new Tag
        {
            Id = Guid.NewGuid(),
            Name = name,
            Category = category,
            CreatedAt = DateTime.UtcNow
        };

        _dbContext.Tags.Add(newTag);
        await _dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return newTag.Id;
    }
}

