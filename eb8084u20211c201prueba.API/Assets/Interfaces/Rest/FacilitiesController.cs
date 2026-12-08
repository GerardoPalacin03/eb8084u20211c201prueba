using System.Net.Mime;
using Microsoft.AspNetCore.Mvc;
using eb8084u20211c201prueba.API.Assets.Application.CommandServices;
using eb8084u20211c201prueba.API.Assets.Application.QueryServices;
using eb8084u20211c201prueba.API.Assets.Domain.Model.Queries;
using eb8084u20211c201prueba.API.Assets.Interfaces.Rest.Resources;
using eb8084u20211c201prueba.API.Assets.Interfaces.Rest.Transform;
using ProblemDetailsFactory = eb8084u20211c201prueba.API.Shared.Interfaces.Rest.ProblemDetails.ProblemDetailsFactory;

namespace eb8084u20211c201prueba.API.Assets.Interfaces.Rest;

/// <summary>REST endpoints of the medical facilities.</summary>
/// <remarks>Gerardo Palacin</remarks>
[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[Tags("Facilities")]
public class FacilitiesController(
    IFacilityCommandService facilityCommandService,
    IFacilityQueryService facilityQueryService,
    ProblemDetailsFactory problemDetailsFactory)
    : ControllerBase
{
    /// <summary>Registers a medical facility.</summary>
    /// <param name="resource">Data of the facility.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>201 with the created facility, 400 or 409.</returns>
    [HttpPost]
    [EndpointSummary("Create a facility")]
    [EndpointDescription("Registers a medical facility. The id is generated.")]
    [ProducesResponseType(typeof(FacilityResource), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreateFacility([FromBody] CreateFacilityResource resource,
        CancellationToken cancellationToken)
    {
        var createFacilityCommand = CreateFacilityCommandFromResourceAssembler.ToCommandFromResource(resource);
        var result = await facilityCommandService.Handle(createFacilityCommand, cancellationToken);
        return AssetsActionResultAssembler.ToActionResultFromCreateFacilityResult(
            this,
            result,
            problemDetailsFactory,
            facility => CreatedAtAction(nameof(GetFacilityById), new { facilityId = facility.Id },
                FacilityResourceFromEntityAssembler.ToResourceFromEntity(facility)));
    }

    /// <summary>Gets a medical facility by id.</summary>
    /// <param name="facilityId">Facility identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>200 with the facility or 404.</returns>
    [HttpGet("{facilityId:int}")]
    [EndpointSummary("Get a facility by id")]
    [EndpointDescription("Returns the medical facility with the given id.")]
    [ProducesResponseType(typeof(FacilityResource), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetFacilityById([FromRoute] int facilityId, CancellationToken cancellationToken)
    {
        var getFacilityByIdQuery = new GetFacilityByIdQuery(facilityId);
        var facility = await facilityQueryService.Handle(getFacilityByIdQuery, cancellationToken);
        return AssetsActionResultAssembler.ToActionResultFromGetFacilityByIdResult(
            this,
            facility,
            problemDetailsFactory,
            found => Ok(FacilityResourceFromEntityAssembler.ToResourceFromEntity(found)));
    }
}
