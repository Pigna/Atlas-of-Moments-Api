using AtlasOfMoments.Database.Models;
using Sieve.Services;

namespace AtlasOfMoments.Core.Services;

public class ApplicationSieveProcessor : SieveProcessor
{
    public ApplicationSieveProcessor(Microsoft.Extensions.Options.IOptions<Sieve.Models.SieveOptions> options) : base(options)
    {
    }

    protected override SievePropertyMapper MapProperties(SievePropertyMapper mapper)
    {
        // Configure Moment entity for Sieve
        mapper.Property<Moment>(m => m.Title)
            .CanFilter()
            .CanSort();

        mapper.Property<Moment>(m => m.DateTime)
            .CanFilter()
            .CanSort();

        mapper.Property<Moment>(m => m.LocationName)
            .CanFilter()
            .CanSort();

        mapper.Property<Moment>(m => m.CreatedByUserId)
            .CanFilter();

        mapper.Property<Moment>(m => m.MomentTypeId)
            .CanFilter();

        mapper.Property<Moment>(m => m.CreatedAt)
            .CanFilter()
            .CanSort();

        return mapper;
    }
}

