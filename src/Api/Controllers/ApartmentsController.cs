using Api.Dtos;
using Api.Modules.Errors;
using Application.Apartments.Commands;
using Application.Common.Interfaces.Queries;
using Domain.Apartments;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("apartments")]
[ApiController]
public class ApartmentsController(
    ISender sender,
    IApartmentQueries apartmentQueries,
    IApartmentImageQueries imageQueries) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ApartmentDto>>> GetApartments(CancellationToken cancellationToken)
    {
        var apartments = await apartmentQueries.GetAll(cancellationToken);

        return apartments.Select(ApartmentDto.FromDomainModel).ToList();
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApartmentDto>> GetApartment(Guid id, CancellationToken cancellationToken)
    {
        if (id == Guid.Empty)
        {
            ModelState.AddModelError(nameof(id), "Id must not be empty.");
            return ValidationProblem(ModelState);
        }

        var apartment = await apartmentQueries.GetById(new ApartmentId(id), cancellationToken);

        return apartment.Match<ActionResult<ApartmentDto>>(
            current => ApartmentDto.FromDomainModel(current),
            () => NotFound());
    }

    [HttpPost]
    public async Task<ActionResult<ApartmentDto>> CreateApartment(
        [FromBody] CreateApartmentDto request,
        CancellationToken cancellationToken)
    {
        var input = new CreateApartmentCommand
        {
            Title = request.Title,
            Description = request.Description,
            AmenityIds = request.AmenityIds,
            Attributes = request.Attributes?.ToDomainModel()
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<ApartmentDto>>(
            apartment => CreatedAtAction(
                nameof(GetApartment),
                new { id = apartment.Id.Value },
                ApartmentDto.FromDomainModel(apartment)),
            error => error.ToObjectResult());
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ApartmentDto>> UpdateApartment(
        Guid id,
        [FromBody] UpdateApartmentDto request,
        CancellationToken cancellationToken)
    {
        var input = new UpdateApartmentCommand
        {
            ApartmentId = id,
            Title = request.Title,
            Description = request.Description,
            AmenityIds = request.AmenityIds,
            Attributes = request.Attributes?.ToDomainModel()
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<ApartmentDto>>(
            apartment => ApartmentDto.FromDomainModel(apartment),
            error => error.ToObjectResult());
    }

    [HttpGet("{id:guid}/images")]
    public async Task<ActionResult<IReadOnlyList<ApartmentImageDto>>> GetApartmentImages(
        Guid id,
        CancellationToken cancellationToken)
    {
        if (id == Guid.Empty)
        {
            ModelState.AddModelError(nameof(id), "Id must not be empty.");
            return ValidationProblem(ModelState);
        }

        var apartmentId = new ApartmentId(id);
        var apartment = await apartmentQueries.GetById(apartmentId, cancellationToken);

        if (apartment.IsNone)
        {
            return NotFound();
        }

        var images = await imageQueries.GetByApartmentId(apartmentId, cancellationToken);

        return images.Select(ApartmentImageDto.FromDomainModel).ToList();
    }

    [HttpPost("{id:guid}/images")]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<ApartmentImageDto>> UploadApartmentImage(
        Guid id,
        [FromForm] IFormFile? file,
        CancellationToken cancellationToken)
    {
        if (file is null || file.Length == 0)
        {
            ModelState.AddModelError(nameof(file), "A non-empty file is required.");
            return ValidationProblem(ModelState);
        }

        await using var stream = file.OpenReadStream();

        var input = new UploadApartmentImageCommand
        {
            ApartmentId = id,
            FileName = file.FileName,
            Content = stream
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<ApartmentImageDto>>(
            image => CreatedAtAction(
                nameof(GetApartment),
                new { id },
                ApartmentImageDto.FromDomainModel(image)),
            error => error.ToObjectResult());
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> DeleteApartment(Guid id, CancellationToken cancellationToken)
    {
        var input = new DeleteApartmentCommand
        {
            ApartmentId = id
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult>(
            _ => NoContent(),
            error => error.ToObjectResult());
    }
}
