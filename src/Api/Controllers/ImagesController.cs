using Api.Modules.Errors;
using Application.Apartments.Commands;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Queries;
using Domain.Apartments;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("images")]
[ApiController]
public class ImagesController(
    ISender sender,
    IApartmentImageQueries imageQueries,
    IFileStorage fileStorage) : ControllerBase
{
    [HttpGet("{id:guid}")]
    public async Task<ActionResult> DownloadImage(Guid id, CancellationToken cancellationToken)
    {
        if (id == Guid.Empty)
        {
            ModelState.AddModelError(nameof(id), "Id must not be empty.");
            return ValidationProblem(ModelState);
        }

        var image = await imageQueries.GetById(new ApartmentImageId(id), cancellationToken);

        var current = image.Match<ApartmentImage?>(stored => stored, () => null);

        return current is null
            ? NotFound()
            : await Download(current, cancellationToken);
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> DeleteImage(Guid id, CancellationToken cancellationToken)
    {
        var input = new DeleteApartmentImageCommand
        {
            ImageId = id
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult>(
            _ => NoContent(),
            error => error.ToObjectResult());
    }

    private async Task<ActionResult> Download(
        ApartmentImage image,
        CancellationToken cancellationToken)
    {
        var extension = Path.GetExtension(image.OriginalName).ToLowerInvariant();

        var content = await fileStorage.OpenReadAsync(
            image.ApartmentId.Value,
            image.Id.Value,
            extension,
            cancellationToken);

        if (content is null)
        {
            return NotFound();
        }

        return File(content, GetContentType(extension), image.OriginalName);
    }

    private static string GetContentType(string extension) => extension switch
    {
        ".jpg" or ".jpeg" => "image/jpeg",
        ".png" => "image/png",
        ".webp" => "image/webp",
        _ => "application/octet-stream"
    };
}
