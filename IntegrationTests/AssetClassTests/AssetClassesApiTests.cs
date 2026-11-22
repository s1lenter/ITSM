using System.Net;
using System.Net.Http.Json;
using API;
using Application.DTOs.AssetClasses;
using Domain.Entities;
using FluentAssertions;
using Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace IntegrationTests;

[TestFixture]
[NonParallelizable]
public sealed class AssetClassesApiTests
{
    private PostgreSqlTestFixture _postgres = null!;
    private WebApplicationFactory<Program> _factory = null!;
    private HttpClient _client = null!;

    [OneTimeSetUp]
    public async Task OneTimeSetUp()
    {
        _postgres = new PostgreSqlTestFixture();
        await _postgres.StartAsync();

        _factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            builder.ConfigureServices(services =>
            {
                services.RemoveAll<IDbContextOptionsConfiguration<ApplicationDbContext>>();
                services.RemoveAll<DbContextOptions<ApplicationDbContext>>();
                services.RemoveAll<ApplicationDbContext>();
                services.AddDbContext<ApplicationDbContext>(options => options.UseNpgsql(_postgres.ConnectionString));
            }));

        _client = _factory.CreateClient();
    }

    [SetUp]
    public async Task SetUp()
    {
        await using var scope = _factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await db.Database.ExecuteSqlRawAsync("TRUNCATE TABLE \"AssetClasses\" RESTART IDENTITY CASCADE");
    }

    [Test]
    public async Task Should_Create_ReturnsCreatedLocation_AndPersistsClass()
    {
        var response = await _client.PostAsJsonAsync("/api/asset-classes", new CreateAssetClassRequest { Name = "Laptop" });

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var created = await response.Content.ReadFromJsonAsync<AssetClassResponse>();
        created.Should().NotBeNull();
        created!.Id.Should().BePositive();
        created.Name.Should().Be("Laptop");
        response.Headers.Location.Should().NotBeNull();

        var get = await _client.GetFromJsonAsync<AssetClassResponse>($"/api/asset-classes/{created.Id}");
        get.Should().BeEquivalentTo(created);
    }

    [Test]
    public async Task Should_GetAll_ReturnsEmptyThenCreatedItems()
    {
        (await _client.GetFromJsonAsync<AssetClassResponse[]>("/api/asset-classes")).Should().BeEmpty();
        await _client.PostAsJsonAsync("/api/asset-classes", new CreateAssetClassRequest { Name = "Zeta" });
        await _client.PostAsJsonAsync("/api/asset-classes", new CreateAssetClassRequest { Name = "Alpha" });

        var result = await _client.GetFromJsonAsync<AssetClassResponse[]>("/api/asset-classes");
        result!.Select(x => x.Name).Should().ContainInOrder("Alpha", "Zeta");
    }

    [Test]
    public async Task Should_GetById_ReturnsNotFound_ForMissingAndMalformedIds()
    {
        (await _client.GetAsync("/api/asset-classes/999999")).StatusCode.Should().Be(HttpStatusCode.NotFound);
        (await _client.GetAsync("/api/asset-classes/not-a-number")).StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Test]
    public async Task Should_Update_ChangesName_AndReturnsNotFoundForMissingId()
    {
        var created = await CreateAsync("Before");
        var response = await _client.PutAsJsonAsync($"/api/asset-classes/{created.Id}", new UpdateAssetClassRequest { Name = "After" });

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        (await response.Content.ReadFromJsonAsync<AssetClassResponse>())!.Name.Should().Be("After");
        (await _client.PutAsJsonAsync("/api/asset-classes/987654", new UpdateAssetClassRequest { Name = "Missing" }))
            .StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Test]
    public async Task Should_Delete_RemovesClass_AndReturnsNotFoundWhenRepeated()
    {
        var created = await CreateAsync("To delete");
        (await _client.DeleteAsync($"/api/asset-classes/{created.Id}")).StatusCode.Should().Be(HttpStatusCode.NoContent);
        (await _client.GetAsync($"/api/asset-classes/{created.Id}")).StatusCode.Should().Be(HttpStatusCode.NotFound);
        (await _client.DeleteAsync($"/api/asset-classes/{created.Id}")).StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [TestCase("", HttpStatusCode.BadRequest)]
    [TestCase(null, HttpStatusCode.BadRequest)]
    public async Task Should_Create_RejectsMissingName(string? name, HttpStatusCode expected)
    {
        (await _client.PostAsJsonAsync("/api/asset-classes", new { name })).StatusCode.Should().Be(expected);
    }

    [Test]
    public async Task Should_Create_RejectsNameLongerThanMaximum()
    {
        var response = await _client.PostAsJsonAsync("/api/asset-classes", new { name = new string('x', 151) });
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Test]
    public async Task Should_Delete_ReturnsServerError_WhenClassIsReferencedByAsset()
    {
        var assetClass = await CreateAsync("In use");
        await using (var scope = _factory.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var stage = new Stage { Name = "Purchased" };
            db.Stages.Add(stage);
            await db.SaveChangesAsync();
            db.Assets.Add(new Asset { Name = "Test asset", Code = Guid.NewGuid().ToString("N"), ClassId = assetClass.Id, StageId = stage.Id });
            await db.SaveChangesAsync();
        }

        var response = await _client.DeleteAsync($"/api/asset-classes/{assetClass.Id}");
        response.StatusCode.Should().Be(HttpStatusCode.InternalServerError);
    }

    private async Task<AssetClassResponse> CreateAsync(string name)
    {
        var response = await _client.PostAsJsonAsync("/api/asset-classes", new CreateAssetClassRequest { Name = name });
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        return (await response.Content.ReadFromJsonAsync<AssetClassResponse>())!;
    }

    [OneTimeTearDown]
    public async Task OneTimeTearDown()
    {
        _client.Dispose();
        await _factory.DisposeAsync();
        await _postgres.DisposeAsync();
    }
}
