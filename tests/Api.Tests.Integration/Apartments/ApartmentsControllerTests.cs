using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Api.Dtos;
using Domain.Amenities;
using Domain.Apartments;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data.Amenities;
using Tests.Data.Apartments;
using Xunit;

namespace Api.Tests.Integration.Apartments;

public class ApartmentsControllerTests : BaseIntegrationTest, IAsyncLifetime
{
    private const string ApartmentsRoute = "apartments";

    private readonly Amenity _firstAmenity;
    private readonly Amenity _secondAmenity;
    private readonly Apartment _testApartment;
    private readonly ApartmentImage _testImage;

    public ApartmentsControllerTests(IntegrationTestWebFactory factory) : base(factory)
    {
        _firstAmenity = AmenitiesTestData.FirstTestAmenity();
        _secondAmenity = AmenitiesTestData.SecondTestAmenity();
        _testApartment = ApartmentsTestData.FirstTestApartment(_firstAmenity.Id);
        _testImage = ApartmentImage.New(ApartmentImageId.New(), "photo.png", _testApartment.Id);
    }

    [Fact]
    public async Task ShouldListApartmentsWithAmenities()
    {
        // Arrange
        var route = ApartmentsRoute;

        // Act
        var response = await Client.GetAsync(route);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var responseDto = await response.Content.ReadFromJsonAsync<List<ApartmentDto>>();
        responseDto.Should().NotBeNull();
        responseDto!.Should().ContainSingle();

        var apartment = responseDto.Single();
        apartment.Id.Should().Be(_testApartment.Id.Value);
        apartment.Title.Should().Be(_testApartment.Title);
        apartment.Amenities.Should().ContainSingle(
            amenity => amenity.Id == _firstAmenity.Id.Value && amenity.Name == _firstAmenity.Name);
    }

    [Fact]
    public async Task ShouldCreateApartment()
    {
        // Arrange
        var request = new CreateApartmentDto(
            Title: "New apartment near the river",
            Description: "A fresh listing with a river view and two bedrooms.",
            AmenityIds: [_secondAmenity.Id.Value],
            Attributes: new ApartmentAttributesDto(
                Floor: 4,
                TotalFloors: 10,
                YearBuilt: 2021,
                Address: "River 12",
                Area: 72.5m,
                Rooms: 2,
                Price: 158000m));

        // Act
        var response = await Client.PostAsJsonAsync(ApartmentsRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var responseDto = await response.Content.ReadFromJsonAsync<ApartmentDto>();
        responseDto.Should().NotBeNull();
        responseDto!.Title.Should().Be(request.Title);
        responseDto.Amenities.Should().ContainSingle(amenity => amenity.Id == _secondAmenity.Id.Value);

        var dbApartment = await Context.Apartments
            .Include(x => x.Amenities)
            .FirstOrDefaultAsync(x => x.Id == new ApartmentId(responseDto.Id));
        dbApartment.Should().NotBeNull();
        dbApartment!.Title.Should().Be(request.Title);
        dbApartment.Attributes.Floor.Should().Be(4);
        dbApartment.Attributes.TotalFloors.Should().Be(10);
        dbApartment.Attributes.YearBuilt.Should().Be(2021);
        dbApartment.Attributes.Address.Should().Be("River 12");
        dbApartment.Attributes.Area.Should().Be(72.5m);
        dbApartment.Attributes.Rooms.Should().Be(2);
        dbApartment.Attributes.Price.Should().Be(158000m);
        dbApartment.Amenities.Should().ContainSingle(link => link.AmenityId == _secondAmenity.Id);

        Factory.EmailSendingService.SentApartments.Should().ContainSingle(
            apartment => apartment.Id == new ApartmentId(responseDto.Id));
    }

    [Fact]
    public async Task ShouldNotGetApartmentBecauseIdIsEmpty()
    {
        // Arrange
        var route = $"{ApartmentsRoute}/{Guid.Empty}";

        // Act
        var response = await Client.GetAsync(route);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ShouldNotCreateApartmentBecauseAmenityNotFound()
    {
        // Arrange
        var missingAmenityId = Guid.NewGuid();
        var request = new CreateApartmentDto(
            Title: "Apartment with an unknown amenity",
            Description: "This listing references an amenity that does not exist.",
            AmenityIds: [missingAmenityId]);

        // Act
        var response = await Client.PostAsJsonAsync(ApartmentsRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);

        var body = await response.Content.ReadAsStringAsync();
        body.Should().Contain(missingAmenityId.ToString());
        (await Context.Apartments.CountAsync()).Should().Be(1);
    }

    [Fact]
    public async Task ShouldNotCreateApartmentBecauseTitleAlreadyTaken()
    {
        // Arrange
        var request = new CreateApartmentDto(
            Title: _testApartment.Title,
            Description: "A duplicate listing with an already used title.",
            AmenityIds: [_firstAmenity.Id.Value]);

        // Act
        var response = await Client.PostAsJsonAsync(ApartmentsRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
        (await Context.Apartments.CountAsync()).Should().Be(1);
    }

    [Fact]
    public async Task ShouldNotCreateApartmentBecauseAttributesAreInvalid()
    {
        // Arrange
        var request = new CreateApartmentDto(
            Title: "Apartment with invalid attributes",
            Description: "This listing has a negative area, which is not allowed.",
            AmenityIds: [_firstAmenity.Id.Value],
            Attributes: new ApartmentAttributesDto(Area: -5, Rooms: 0));

        // Act
        var response = await Client.PostAsJsonAsync(ApartmentsRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        response.Content.Headers.ContentType!.MediaType.Should().Be("application/problem+json");
        (await Context.Apartments.CountAsync()).Should().Be(1);
    }

    [Fact]
    public async Task ShouldNotCreateApartmentBecauseRequestIsInvalid()
    {
        // Arrange
        var request = new CreateApartmentDto(
            Title: "ab",
            Description: "ok",
            AmenityIds: []);

        // Act
        var response = await Client.PostAsJsonAsync(ApartmentsRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        response.Content.Headers.ContentType!.MediaType.Should().Be("application/problem+json");
        (await Context.Apartments.CountAsync()).Should().Be(1);
    }

    [Fact]
    public async Task ShouldUpdateApartmentAndSyncAmenities()
    {
        // Arrange
        var route = $"{ApartmentsRoute}/{_testApartment.Id.Value}";
        var request = new UpdateApartmentDto(
            Title: "Updated apartment title",
            Description: "Updated description of the apartment after renovation.",
            AmenityIds: [_secondAmenity.Id.Value],
            Attributes: new ApartmentAttributesDto(Floor: 7, TotalFloors: 12, YearBuilt: 1999));

        // Act
        var response = await Client.PutAsJsonAsync(route, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var dbApartment = await Context.Apartments
            .Include(x => x.Amenities)
            .FirstOrDefaultAsync(x => x.Id == _testApartment.Id);
        dbApartment.Should().NotBeNull();
        dbApartment!.Title.Should().Be(request.Title);
        dbApartment.Description.Should().Be(request.Description);
        dbApartment.Attributes.Floor.Should().Be(7);
        dbApartment.UpdatedAt.Should().NotBeNull();
        dbApartment.Amenities.Should().ContainSingle(link => link.AmenityId == _secondAmenity.Id);
        dbApartment.Amenities.Should().NotContain(link => link.AmenityId == _firstAmenity.Id);
    }

    [Fact]
    public async Task ShouldNotUpdateApartmentBecauseAmenityNotFound()
    {
        // Arrange
        var route = $"{ApartmentsRoute}/{_testApartment.Id.Value}";
        var request = new UpdateApartmentDto(
            Title: "Updated apartment title",
            Description: "Updated description that references a missing amenity.",
            AmenityIds: [Guid.NewGuid()]);

        // Act
        var response = await Client.PutAsJsonAsync(route, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);

        var dbApartment = await Context.Apartments
            .Include(x => x.Amenities)
            .FirstOrDefaultAsync(x => x.Id == _testApartment.Id);
        dbApartment.Should().NotBeNull();
        dbApartment!.Title.Should().Be(_testApartment.Title);
        dbApartment.Amenities.Should().ContainSingle(link => link.AmenityId == _firstAmenity.Id);
    }

    [Fact]
    public async Task ShouldNotUpdateApartmentBecauseApartmentNotFound()
    {
        // Arrange
        var route = $"{ApartmentsRoute}/{Guid.NewGuid()}";
        var request = new UpdateApartmentDto(
            Title: "Updated apartment title",
            Description: "Updated description for an apartment that does not exist.",
            AmenityIds: [_firstAmenity.Id.Value]);

        // Act
        var response = await Client.PutAsJsonAsync(route, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldUploadApartmentImage()
    {
        // Arrange
        var route = $"{ApartmentsRoute}/{_testApartment.Id.Value}/images";
        using var form = new MultipartFormDataContent();
        using var fileContent = new ByteArrayContent([1, 2, 3, 4]);
        fileContent.Headers.ContentType = new MediaTypeHeaderValue("image/png");
        form.Add(fileContent, "file", "photo.png");

        // Act
        var response = await Client.PostAsync(route, form);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var responseDto = await response.Content.ReadFromJsonAsync<ApartmentImageDto>();
        responseDto.Should().NotBeNull();
        responseDto!.OriginalName.Should().Be("photo.png");

        var dbImage = await Context.ApartmentImages
            .FirstOrDefaultAsync(x => x.Id == new ApartmentImageId(responseDto.Id));
        dbImage.Should().NotBeNull();
        dbImage!.ApartmentId.Should().Be(_testApartment.Id);

        Factory.FileStorage.Files.Should().ContainSingle(file =>
            file.ApartmentId == _testApartment.Id.Value &&
            file.ImageId == responseDto.Id &&
            file.Extension == ".png");
    }

    [Fact]
    public async Task ShouldNotUploadApartmentImageBecauseApartmentNotFound()
    {
        // Arrange
        var apartmentId = Guid.NewGuid();
        var route = $"{ApartmentsRoute}/{apartmentId}/images";
        using var form = new MultipartFormDataContent();
        using var fileContent = new ByteArrayContent([1, 2, 3, 4]);
        fileContent.Headers.ContentType = new MediaTypeHeaderValue("image/png");
        form.Add(fileContent, "file", "photo.png");

        // Act
        var response = await Client.PostAsync(route, form);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        (await Context.ApartmentImages.AnyAsync(x => x.ApartmentId == new ApartmentId(apartmentId)))
            .Should().BeFalse();
        Factory.FileStorage.Files.Should().NotContain(file => file.ApartmentId == apartmentId);
    }

    [Fact]
    public async Task ShouldDeleteApartmentAndLinks()
    {
        // Arrange
        var route = $"{ApartmentsRoute}/{_testApartment.Id.Value}";
        SeedImageFile();

        // Act
        var response = await Client.DeleteAsync(route);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var dbApartment = await Context.Apartments
            .FirstOrDefaultAsync(x => x.Id == _testApartment.Id);
        dbApartment.Should().BeNull();
        (await Context.Set<ApartmentAmenity>().CountAsync()).Should().Be(0);
        (await Context.ApartmentImages.CountAsync()).Should().Be(0);
        Factory.FileStorage.Files.Should().BeEmpty();
    }

    [Fact]
    public async Task ShouldListApartmentImages()
    {
        // Arrange
        var route = $"{ApartmentsRoute}/{_testApartment.Id.Value}/images";

        // Act
        var response = await Client.GetAsync(route);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var responseDto = await response.Content.ReadFromJsonAsync<List<ApartmentImageDto>>();
        responseDto.Should().NotBeNull();
        responseDto!.Should().ContainSingle(image =>
            image.Id == _testImage.Id.Value && image.OriginalName == _testImage.OriginalName);
    }

    [Fact]
    public async Task ShouldNotListApartmentImagesBecauseApartmentNotFound()
    {
        // Arrange
        var route = $"{ApartmentsRoute}/{Guid.NewGuid()}/images";

        // Act
        var response = await Client.GetAsync(route);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldDownloadApartmentImage()
    {
        // Arrange
        SeedImageFile();
        var route = $"images/{_testImage.Id.Value}";

        // Act
        var response = await Client.GetAsync(route);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        response.Content.Headers.ContentType!.MediaType.Should().Be("image/png");
        (await response.Content.ReadAsByteArrayAsync()).Should().Equal(1, 2, 3, 4);
    }

    [Fact]
    public async Task ShouldNotDownloadApartmentImageBecauseFileIsMissing()
    {
        // Arrange
        var route = $"images/{_testImage.Id.Value}";

        // Act
        var response = await Client.GetAsync(route);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldDeleteApartmentImage()
    {
        // Arrange
        SeedImageFile();
        var route = $"images/{_testImage.Id.Value}";

        // Act
        var response = await Client.DeleteAsync(route);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var dbImage = await Context.ApartmentImages
            .FirstOrDefaultAsync(x => x.Id == _testImage.Id);
        dbImage.Should().BeNull();
        Factory.FileStorage.Files.Should().BeEmpty();
    }

    [Fact]
    public async Task ShouldNotDeleteApartmentImageBecauseNotFound()
    {
        // Arrange
        var route = $"images/{Guid.NewGuid()}";

        // Act
        var response = await Client.DeleteAsync(route);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldNotDeleteApartmentBecauseApartmentNotFound()
    {
        // Arrange
        var route = $"{ApartmentsRoute}/{Guid.NewGuid()}";

        // Act
        var response = await Client.DeleteAsync(route);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        (await Context.Apartments.CountAsync()).Should().Be(1);
    }

    private void SeedImageFile() =>
        Factory.FileStorage.Files.Add(new StoredFile(
            _testApartment.Id.Value,
            _testImage.Id.Value,
            ".png",
            [1, 2, 3, 4],
            $"{_testApartment.Id.Value}/{_testImage.Id.Value}.png"));

    public async Task InitializeAsync()
    {
        Factory.EmailSendingService.SentApartments.Clear();
        Factory.FileStorage.Files.Clear();

        await Context.Amenities.AddRangeAsync(_firstAmenity, _secondAmenity);
        await Context.SaveChangesAsync();

        await Context.Apartments.AddAsync(_testApartment);
        await Context.SaveChangesAsync();

        await Context.ApartmentImages.AddAsync(_testImage);
        await Context.SaveChangesAsync();

        Context.ChangeTracker.Clear();
    }

    public async Task DisposeAsync()
    {
        Context.ApartmentImages.RemoveRange(Context.ApartmentImages);
        await Context.SaveChangesAsync();

        Context.Apartments.RemoveRange(Context.Apartments);
        await Context.SaveChangesAsync();

        Context.Amenities.RemoveRange(Context.Amenities);
        await Context.SaveChangesAsync();

        Context.ChangeTracker.Clear();
    }
}
