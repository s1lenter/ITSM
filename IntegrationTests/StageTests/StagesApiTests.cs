using System.Net;
using System.Net.Http.Json;
using API;
using Application.DTOs.Stages;
using FluentAssertions;
using Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace IntegrationTests;

[TestFixture, NonParallelizable]
public sealed class StagesApiTests
{
    private PostgreSqlTestFixture _pg = null!;
    private WebApplicationFactory<Program> _factory = null!;
    private HttpClient _client = null!;

    [OneTimeSetUp]
    public async Task OneTimeSetUp()
    {
        _pg = new PostgreSqlTestFixture();
        await _pg.StartAsync();
        _factory = new WebApplicationFactory<Program>().WithWebHostBuilder(b => b.ConfigureServices(s =>
        {
            s.RemoveAll<IDbContextOptionsConfiguration<ApplicationDbContext>>();
            s.RemoveAll<DbContextOptions<ApplicationDbContext>>();
            s.RemoveAll<ApplicationDbContext>();
            s.AddDbContext<ApplicationDbContext>(o => o.UseNpgsql(_pg.ConnectionString));
        }));
        _client = _factory.CreateClient();
    }

    [SetUp]
    public async Task SetUp()
    {
        await using var scope = _factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await db.Database.ExecuteSqlRawAsync("TRUNCATE TABLE \"Stages\" RESTART IDENTITY CASCADE");
    }

    [Test]
    public async Task Should_CreateStage_AndReadIt()
    {
        var response = await _client.PostAsJsonAsync("/api/stages", new CreateStageRequest { Name = "Purchased" });
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var dto = (await response.Content.ReadFromJsonAsync<StageResponse>())!;
        dto.Id.Should().BePositive();
        dto.Name.Should().Be("Purchased");
        response.Headers.Location.Should().NotBeNull();

        var result = await _client.GetFromJsonAsync<StageResponse>($"/api/stages/{dto.Id}");
        result.Should().BeEquivalentTo(dto);
    }

    [Test]
    public async Task Should_ReturnEmptyList()
    {
        var result = await _client.GetFromJsonAsync<StageResponse[]>("/api/stages");
        result.Should().BeEmpty();
    }

    [Test]
    public async Task Should_ReturnOrderedStages_AndEmptyList()
    {
        await CreateAsync("Warehouse");
        await CreateAsync("Purchased");

        var result = await _client.GetFromJsonAsync<StageResponse[]>("/api/stages");
        result!.Select(x => x.Name).Should().ContainInOrder("Purchased", "Warehouse");
    }

    [TestCase("9999")]
    [TestCase("none")]
    public async Task Should_ReturnNotFound_WhenGettingMissingOrMalformedId(string id)
    {
        var result = await _client.GetAsync($"/api/stages/{id}");
        result.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Test]
    public async Task Should_UpdateStage_WhenItExists()
    {
        var stage = await CreateAsync("Before");
        var response = await _client.PutAsJsonAsync($"/api/stages/{stage.Id}", new UpdateStageRequest { Name = "After" });
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await response.Content.ReadFromJsonAsync<StageResponse>();
        result!.Name.Should().Be("After");
    }

    [Test]
    public async Task Should_ReturnNotFound_WhenUpdatingMissingStage()
    {
        var result = await _client.PutAsJsonAsync("/api/stages/98765", new UpdateStageRequest { Name = "After" });
        result.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Test]
    public async Task Should_ReturnNotFound_WhenDeletingMissingStage()
    {
        var result = await _client.DeleteAsync("/api/stages/98765");
        result.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [TestCase("")]
    [TestCase(null)]
    public async Task Should_RejectCreate_WhenNameIsMissing(string? name)
    {
        var result = await _client.PostAsJsonAsync("/api/stages", new { name });
        result.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Test]
    public async Task Should_RejectCreate_WhenNameExceedsLimit()
    {
        var result = await _client.PostAsJsonAsync("/api/stages", new { name = new string('x', 101) });
        result.StatusCode.Should() .Be(HttpStatusCode.BadRequest);
    }

    private async Task<StageResponse> CreateAsync(string name)
    {
        var response = await _client.PostAsJsonAsync("/api/stages", new CreateStageRequest { Name = name });
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        return (await response.Content.ReadFromJsonAsync<StageResponse>())!;
    }

    [OneTimeTearDown]
    public async Task OneTimeTearDown()
    {
        _client.Dispose();
        await _factory.DisposeAsync();
        await _pg.DisposeAsync();
    }
}
