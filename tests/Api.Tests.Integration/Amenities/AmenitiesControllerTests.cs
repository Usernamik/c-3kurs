using System.Net;
using System.Net.Http.Json;
using Api.Dtos;
using Domain.Amenities;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data.Amenities;
using Xunit;

namespace Api.Tests.Integration.Amenities;

public class AmenitiesControllerTests : BaseIntegrationTest, IAsyncLifetime
{
    private const string AmenitiesRoute = "amenities";

    private readonly Amenity _testAmenity;

    public AmenitiesControllerTests(IntegrationTestWebFactory factory) : base(factory)
    {
        _testAmenity = AmenitiesTestData.SecondTestAmenity();
    }

    [Fact]
    public async Task ShouldCreateAmenity()
    {
        // Arrange
        var request = new CreateAmenityDto(Name: "Balcony");

        // Act
        var response = await Client.PostAsJsonAsync(AmenitiesRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var responseDto = await response.Content.ReadFromJsonAsync<AmenityDto>();
        responseDto.Should().NotBeNull();

        var dbAmenity = await Context.Amenities
            .FirstOrDefaultAsync(x => x.Id == new AmenityId(responseDto!.Id));
        dbAmenity.Should().NotBeNull();
        dbAmenity!.Name.Should().Be("Balcony");
        dbAmenity.CreatedAt.Kind.Should().Be(DateTimeKind.Utc);
    }

    [Fact]
    public async Task ShouldNotCreateAmenityBecauseNameAlreadyTaken()
    {
        // Arrange
        var request = new CreateAmenityDto(Name: _testAmenity.Name);

        // Act
        var response = await Client.PostAsJsonAsync(AmenitiesRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
        (await Context.Amenities.CountAsync()).Should().Be(1);

        var dbAmenity = await Context.Amenities
            .SingleAsync(x => x.Name == _testAmenity.Name);
        dbAmenity.Id.Should().Be(_testAmenity.Id);
    }

    [Fact]
    public async Task ShouldNotCreateAmenityBecauseRequestIsInvalid()
    {
        // Arrange
        var request = new CreateAmenityDto(Name: string.Empty);

        // Act
        var response = await Client.PostAsJsonAsync(AmenitiesRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        response.Content.Headers.ContentType!.MediaType.Should().Be("application/problem+json");
        (await Context.Amenities.CountAsync()).Should().Be(1);
    }

    [Fact]
    public async Task ShouldGetAmenity()
    {
        // Arrange
        var route = $"{AmenitiesRoute}/{_testAmenity.Id.Value}";

        // Act
        var response = await Client.GetAsync(route);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var responseDto = await response.Content.ReadFromJsonAsync<AmenityDto>();
        responseDto.Should().NotBeNull();
        responseDto!.Id.Should().Be(_testAmenity.Id.Value);
        responseDto.Name.Should().Be(_testAmenity.Name);
        responseDto.CreatedAt.Should().BeCloseTo(_testAmenity.CreatedAt, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public async Task ShouldNotGetAmenityBecauseIdIsEmpty()
    {
        // Arrange
        var route = $"{AmenitiesRoute}/{Guid.Empty}";

        // Act
        var response = await Client.GetAsync(route);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ShouldNotGetAmenityBecauseNotFound()
    {
        // Arrange
        var route = $"{AmenitiesRoute}/{Guid.NewGuid()}";

        // Act
        var response = await Client.GetAsync(route);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    public async Task InitializeAsync()
    {
        await Context.Amenities.AddAsync(_testAmenity);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }

    public async Task DisposeAsync()
    {
        Context.Apartments.RemoveRange(Context.Apartments);
        await Context.SaveChangesAsync();

        Context.Amenities.RemoveRange(Context.Amenities);
        await Context.SaveChangesAsync();

        Context.ChangeTracker.Clear();
    }
}
