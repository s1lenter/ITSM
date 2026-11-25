using System.Net;
using System.Net.Http.Json;
using API;
using Application.DTOs.Places;
using FluentAssertions;
using Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace IntegrationTests;

[TestFixture, NonParallelizable]
public sealed class PlacesApiTests
{
    private PostgreSqlTestFixture _postgres = null!;
    private WebApplicationFactory<Program> _factory = null!;
    private HttpClient _client = null!;

    [OneTimeSetUp]
    public async Task OneTimeSetUp()
    {
        _postgres = new PostgreSqlTestFixture();
        await _postgres.StartAsync();
        _factory = new WebApplicationFactory<Program>().WithWebHostBuilder(b => b.ConfigureServices(s =>
        {
            s.RemoveAll<IDbContextOptionsConfiguration<ApplicationDbContext>>();
            s.RemoveAll<DbContextOptions<ApplicationDbContext>>();
            s.RemoveAll<ApplicationDbContext>();
            s.AddDbContext<ApplicationDbContext>(o => o.UseNpgsql(_postgres.ConnectionString));
        }));
        _client = _factory.CreateClient();
    }

    [SetUp]
    public async Task SetUp()
    {
        await using var scope = _factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await db.Database.ExecuteSqlRawAsync("TRUNCATE TABLE \"Places\" RESTART IDENTITY CASCADE");
    }

    [Test]
    public async Task Should_CreatePlace()
    {
        var response = await _client.PostAsJsonAsync("/api/places", new CreatePlaceRequest { Name = "Office" });
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var result = await response.Content.ReadFromJsonAsync<PlaceResponse>();
        result.Should().NotBeNull();
        result!.Name.Should().Be("Office");
    }

    [Test]
    public async Task Should_ReturnPlaces_WhenRequested()
    {
        await CreateAsync("Office");
        var result = await _client.GetFromJsonAsync<PlaceResponse[]>("/api/places");
        result.Should().ContainSingle(x => x.Name == "Office");
    }

    [Test]
    public async Task Should_ReturnNotFound_WhenPlaceMissing()
    {
        var id = Guid.NewGuid();
        var result = await _client.GetAsync($"/api/places/{id}");
        result.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Test]
    public async Task Should_UpdatePlace_WhenFound()
    {
        var place = await CreateAsync("Old");
        var response = await _client.PutAsJsonAsync($"/api/places/{place.Id}", new UpdatePlaceRequest { Name = "New" });
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<PlaceResponse>();
        result!.Name.Should().Be("New");
    }

    [Test]
    public async Task Should_DeletePlace_WhenFound()
    {
        var place = await CreateAsync("Office");
        var response = await _client.DeleteAsync($"/api/places/{place.Id}");
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    [Test]
    public async Task Should_RejectPlace_WhenNameIsMissing()
    {
        var response = await _client.PostAsJsonAsync("/api/places", new { name = "" });
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    private async Task<PlaceResponse> CreateAsync(string name)
    {
        var response = await _client.PostAsJsonAsync("/api/places", new CreatePlaceRequest { Name = name });
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var result = await response.Content.ReadFromJsonAsync<PlaceResponse>();
        return result!;
    }

    [OneTimeTearDown]
    public async Task OneTimeTearDown()
    {
        _client.Dispose();
        await _factory.DisposeAsync();
        await _postgres.DisposeAsync();
    }
}
