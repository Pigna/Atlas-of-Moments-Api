using System;
using System.Net.Mime;
using System.Threading;
using System.Threading.Tasks;
using AtlasOfMoments.Core.Feed;
using AtlasOfMoments.Core.Moments;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Sieve.Models;

namespace AtlasOfMoments.Api.Controllers;

/// <summary>
/// Controller for retrieving moment feeds from map components. Provides endpoints for fetching paginated and filtered moments from specific maps or the default world map.
/// </summary>
[Authorize]
[ApiController]
[Route("[controller]")]
[Consumes(MediaTypeNames.Application.Json)]
[Produces(MediaTypeNames.Application.Json)]
public sealed class FeedController : ControllerBase
{
    private readonly IMediator _mediator;

    /// <summary>
    /// Initializes a new instance of the <see cref="FeedController"/> class.
    /// </summary>
    /// <param name="mediator">The mediator for handling requests</param>
    public FeedController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Gets a paginated feed of moments from a specific map or the default world map.
    /// </summary>
    /// <param name="mapName">Optional name of the map to retrieve moments from. If not specified, uses the default Earth world map.</param>
    /// <param name="sieve">Sieve model for filtering, sorting, and pagination (page, pageSize, filters, sorts). Max page size is 100.</param>
    /// <param name="cancellationToken"></param>
    /// <returns>Paginated list of <see cref="MomentViewModel"/> from the specified map and its descendants</returns>
    /// <br/><br/><see cref="GetFeedHandler"/>
    /// <remarks>
    /// Example usage:
    /// - GET /feed?page=1&amp;pageSize=20
    /// - GET /feed?mapName=Netherlands&amp;page=1&amp;pageSize=20
    /// - GET /feed?filters=Title@=vacation&amp;sorts=-DateTime
    ///
    /// The page size is limited to a maximum of 100 items per page (configured via SieveOptions).
    /// If not specified, defaults to page=1 and pageSize=20.
    /// </remarks>
    [HttpGet]
    public async Task<Results<Ok<GetFeedResponse>, BadRequest<string>, NotFound>> GetFeedAsync(
        [FromQuery] string? mapName = null,
        [FromQuery] SieveModel? sieve = null,
        CancellationToken cancellationToken = default)
    {
        var request = new GetFeedRequest
        {
            MapName = mapName,
            Sieve = sieve ?? new SieveModel()
        };

        var result = await _mediator.Send(request, cancellationToken);

        return result.Match<Results<Ok<GetFeedResponse>, BadRequest<string>, NotFound>>(
            success => TypedResults.Ok(success),
            error => error switch
            {
                GetFeedError.MapNotFound => TypedResults.NotFound(),
                GetFeedError.ErrorRetrievingFeed => TypedResults.BadRequest("An error occurred while retrieving the feed."),
                var _ => throw new ArgumentOutOfRangeException(nameof(error), error, null)
            }
        );
    }
}

