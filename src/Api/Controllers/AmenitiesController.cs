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
}
