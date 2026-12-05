using Api.Dtos;
using Api.Modules.Errors;
using Application.Amenities.Commands;
using Application.Common.Interfaces.Queries;
using Domain.Amenities;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("amenities")]
[ApiController]
public class AmenitiesController(
    ISender sender,
    IAmenityQueries amenityQueries) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<AmenityDto>>> GetAmenities(CancellationToken cancellationToken)
    {
        var amenities = await amenityQueries.GetAll(cancellationToken);

        return amenities.Select(AmenityDto.FromDomainModel).ToList();
    }

    [HttpPost]
    public async Task<ActionResult<AmenityDto>> CreateAmenity(
        [FromBody] CreateAmenityDto request,
        CancellationToken cancellationToken)
    {
        var input = new CreateAmenityCommand
        {
            Name = request.Name
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<AmenityDto>>(
            amenity => CreatedAtAction(
                nameof(GetAmenity),
                new { id = amenity.Id.Value },
                AmenityDto.FromDomainModel(amenity)),
            error => error.ToObjectResult());
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<AmenityDto>> GetAmenity(Guid id, CancellationToken cancellationToken)
    {
        if (id == Guid.Empty)
        {
            ModelState.AddModelError(nameof(id), "Id must not be empty.");
            return ValidationProblem(ModelState);
        }

        var amenity = await amenityQueries.GetById(new AmenityId(id), cancellationToken);

        return amenity.Match<ActionResult<AmenityDto>>(
            current => AmenityDto.FromDomainModel(current),
            () => NotFound());
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<AmenityDto>> UpdateAmenity(
        Guid id,
        [FromBody] UpdateAmenityDto request,
        CancellationToken cancellationToken)
    {
        var input = new UpdateAmenityCommand
        {
            AmenityId = id,
            Name = request.Name
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<AmenityDto>>(
            amenity => AmenityDto.FromDomainModel(amenity),
            error => error.ToObjectResult());
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> DeleteAmenity(Guid id, CancellationToken cancellationToken)
    {
        var input = new DeleteAmenityCommand
        {
            AmenityId = id
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult>(
            _ => NoContent(),
            error => error.ToObjectResult());
    }
}
