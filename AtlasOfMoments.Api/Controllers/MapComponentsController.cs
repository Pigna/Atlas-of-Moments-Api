using System;
using System.Net.Mime;
using System.Threading;
using System.Threading.Tasks;
using AtlasOfMoments.Core.MapComponents;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace AtlasOfMoments.Api.Controllers;

/// <summary>
/// Controller for managing map components in the Atlas of Moments application. Provides endpoints for creating, retrieving, updating, and deleting map components.
/// </summary>
[Authorize]
[ApiController]
[Route("[controller]")]
[Consumes(MediaTypeNames.Application.Json)]
[Produces(MediaTypeNames.Application.Json)]
public sealed class MapComponentsController : ControllerBase
{
    private readonly IMediator _mediator;

    /// <summary>
    /// Initializes a new instance of the <see cref="MapComponentsController"/> class.
    /// </summary>
    /// <param name="mediator">The mediator for handling requests</param>
    public MapComponentsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Gets all map components.
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns>List of <see cref="MapComponentViewModel"/></returns>
    /// <br/><br/><see cref="GetMapComponentsHandler"/>
    [HttpGet]
    public async Task<Results<Ok<GetMapComponentsResponse>, BadRequest<string>>> GetAllAsync(CancellationToken cancellationToken)
    {
        var request = new GetMapComponentsRequest();
        var result = await _mediator.Send(request, cancellationToken);
        return result.Match<Results<Ok<GetMapComponentsResponse>, BadRequest<string>>>(
            success => TypedResults.Ok(success),
            error => error switch
            {
                GetMapComponentsError.ErrorRetrievingMapComponents => TypedResults.BadRequest(
                    "An error occurred while retrieving map components."
                ),
                var _ => throw new ArgumentOutOfRangeException(nameof(error), error, null)
            }
        );
    }

    /// <summary>
    /// Gets a specific map component by ID.
    /// </summary>
    /// <param name="id">The unique identifier of the map component</param>
    /// <param name="cancellationToken"></param>
    /// <returns>The <see cref="MapComponentViewModel"/> with the specified ID</returns>
    /// <br/><br/><see cref="GetMapComponentHandler"/>
    [HttpGet("{id:guid}")]
    public async Task<Results<Ok<GetMapComponentResponse>, BadRequest<string>, NotFound>> GetAsync(Guid id,
        CancellationToken cancellationToken)
    {
        var request = new GetMapComponentRequest
        {
            Id = id
        };

        var result = await _mediator.Send(request, cancellationToken);
        return result.Match<Results<Ok<GetMapComponentResponse>, BadRequest<string>, NotFound>>(
            success => TypedResults.Ok(success),
            error => error switch
            {
                GetMapComponentError.MapComponentNotFound => TypedResults.NotFound(),
                GetMapComponentError.Error => TypedResults.BadRequest("An error occurred while processing the request."),
                var _ => throw new ArgumentOutOfRangeException(nameof(error), error, null)
            }
        );
    }

    /// <summary>
    /// Creates a new map component.
    /// </summary>
    /// <param name="request">The map component data to create</param>
    /// <param name="cancellationToken"></param>
    /// <returns>The newly created <see cref="MapComponentViewModel"/></returns>
    /// <br/><br/><see cref="PostMapComponentHandler"/>
    [HttpPost]
    public async Task<Results<Created<PostMapComponentResponse>, BadRequest<string>>> CreateAsync(
        [FromBody] PostMapComponentRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(request, cancellationToken);
        return result.Match<Results<Created<PostMapComponentResponse>, BadRequest<string>>>(
            success => TypedResults.Created($"/map-components/{success.MapComponent.MapComponentId}", success),
            error => error switch
            {
                PostMapComponentError.NameRequired => TypedResults.BadRequest("Name is required."),
                PostMapComponentError.ErrorSavingMapComponent => TypedResults.BadRequest(
                    "An error occurred while creating the map component."
                ),
                var _ => throw new ArgumentOutOfRangeException(nameof(error), error, null)
            }
        );
    }

    /// <summary>
    /// Updates an existing map component.
    /// </summary>
    /// <param name="id">The unique identifier of the map component to update</param>
    /// <param name="request">The updated map component data</param>
    /// <param name="cancellationToken"></param>
    /// <returns>The updated <see cref="MapComponentViewModel"/></returns>
    /// <br/><br/><see cref="PutMapComponentHandler"/>
    [HttpPut("{id:guid}")]
    public async Task<Results<Ok<PutMapComponentResponse>, BadRequest<string>, NotFound>> UpdateAsync(Guid id,
        [FromBody] PutMapComponentRequest request,
        CancellationToken cancellationToken)
    {
        if (id != request.Id)
        {
            return TypedResults.BadRequest("ID mismatch between route and request body.");
        }

        var result = await _mediator.Send(request, cancellationToken);
        return result.Match<Results<Ok<PutMapComponentResponse>, BadRequest<string>, NotFound>>(success => TypedResults.Ok(success),
            error => error switch
            {
                PutMapComponentError.MapComponentNotFound => TypedResults.NotFound(),
                PutMapComponentError.NameRequired => TypedResults.BadRequest("Name is required."),
                PutMapComponentError.ErrorUpdatingMapComponent => TypedResults.BadRequest(
                    "An error occurred while updating the map component."
                ),
                var _ => throw new ArgumentOutOfRangeException(nameof(error), error, null)
            }
        );
    }

    /// <summary>
    /// Deletes a map component.
    /// </summary>
    /// <param name="id">The unique identifier of the map component to delete</param>
    /// <param name="cancellationToken"></param>
    /// <returns>No content on successful deletion</returns>
    /// <br/><br/><see cref="DeleteMapComponentHandler"/>
    [HttpDelete("{id:guid}")]
    public async Task<Results<NoContent, BadRequest<string>, NotFound>> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var request = new DeleteMapComponentRequest
        {
            Id = id
        };

        var result = await _mediator.Send(request, cancellationToken);
        return result.Match<Results<NoContent, BadRequest<string>, NotFound>>(_ => TypedResults.NoContent(),
            error => error switch
            {
                DeleteMapComponentError.MapComponentNotFound => TypedResults.NotFound(),
                DeleteMapComponentError.ErrorDeletingMapComponent => TypedResults.BadRequest(
                    "An error occurred while deleting the map component."
                ),
                var _ => throw new ArgumentOutOfRangeException(nameof(error), error, null)
            }
        );
    }
}
