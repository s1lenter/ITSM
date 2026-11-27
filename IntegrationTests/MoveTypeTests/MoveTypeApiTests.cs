using System.Net;
using System.Net.Http.Json;
using API;
using Application.DTOs.MoveTypes;
using FluentAssertions;
using Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace IntegrationTests.MoveTypeTests;

[TestFixture, NonParallelizable]
public sealed class MoveTypeApiTests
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
        await db.Database.ExecuteSqlRawAsync("TRUNCATE TABLE \"MoveTypes\" CASCADE");
    }

    [Test]
    public async Task Should_CreateMoveType()
    {
        var response =
            await _client.PostAsJsonAsync("/api/move-types", new CreateMoveTypeRequest { Name = "Transfer" });
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var result = await response.Content.ReadFromJsonAsync<MoveTypeResponse>();
        result.Should().NotBeNull();
        result!.Name.Should().Be("Transfer");
    }

    [Test]
    public async Task Should_ReturnMoveTypes()
    {
        await _client.PostAsJsonAsync("/api/move-types", new CreateMoveTypeRequest { Name = "Transfer" });
        var result = await _client.GetFromJsonAsync<MoveTypeResponse[]>("/api/move-types");
        result.Should().ContainSingle(x => x.Name == "Transfer");
    }

    [Test]
    public async Task Should_ReturnNotFound_ForMissingMoveType()
    {
        var id = Guid.NewGuid();
        var response = await _client.GetAsync($"/api/move-types/{id}");
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Test]
    public async Task Should_UpdateMoveType()
    {
        var created = await CreateAsync();
        var response = await _client.PutAsJsonAsync($"/api/move-types/{created.Id}",
            new UpdateMoveTypeRequest { Name = "Updated" });
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<MoveTypeResponse>();
        result!.Name.Should().Be("Updated");
    }

    [Test]
    public async Task Should_DeleteMoveType()
    {
        var created = await CreateAsync();
        var response = await _client.DeleteAsync($"/api/move-types/{created.Id}");
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    [Test]
    public async Task Should_RejectMoveType_WhenNameEmpty()
    {
        var response = await _client.PostAsJsonAsync("/api/move-types", new { name = "" });
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    private async Task<MoveTypeResponse> CreateAsync()
    {
        var response =
            await _client.PostAsJsonAsync("/api/move-types", new CreateMoveTypeRequest { Name = "Transfer" });
        return (await response.Content.ReadFromJsonAsync<MoveTypeResponse>())!;
    }

    [OneTimeTearDown]
    public async Task OneTimeTearDown()
    {
        _client.Dispose();
        await _factory.DisposeAsync();
        await _postgres.DisposeAsync();
    }
}
