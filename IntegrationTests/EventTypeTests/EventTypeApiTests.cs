using System.Net;
using System.Net.Http.Json;
using API;
using Application.DTOs.EventTypes;
using FluentAssertions;
using Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace IntegrationTests.EventTypeTests;

[TestFixture, NonParallelizable]
public sealed class EventTypeApiTests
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
        await db.Database.ExecuteSqlRawAsync("TRUNCATE TABLE \"EventTypes\" RESTART IDENTITY CASCADE");
    }

    [Test]
    public async Task Should_CreateEventType()
    {
        var response =
            await _client.PostAsJsonAsync("/api/event-types", new CreateEventTypeRequest { Name = "Lifecycle" });
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var result = await response.Content.ReadFromJsonAsync<EventTypeResponse>();
        result!.Name.Should().Be("Lifecycle");
    }

    [Test]
    public async Task Should_ReturnEventTypes()
    {
        await _client.PostAsJsonAsync("/api/event-types", new CreateEventTypeRequest { Name = "Lifecycle" });
        var result = await _client.GetFromJsonAsync<EventTypeResponse[]>("/api/event-types");
        result.Should().ContainSingle(x => x.Name == "Lifecycle");
    }

    [Test]
    public async Task Should_ReturnNotFound_ForMissingEventType()
    {
        var response = await _client.GetAsync("/api/event-types/99999");
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Test]
    public async Task Should_UpdateEventType()
    {
        var created = await CreateAsync();
        var response = await _client.PutAsJsonAsync($"/api/event-types/{created.Id}",
            new UpdateEventTypeRequest { Name = "Updated" });
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<EventTypeResponse>();
        result!.Name.Should().Be("Updated");
    }

    [Test]
    public async Task Should_DeleteEventType()
    {
        var created = await CreateAsync();
        var response = await _client.DeleteAsync($"/api/event-types/{created.Id}");
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    [Test]
    public async Task Should_RejectEventType_WhenNameEmpty()
    {
        var response = await _client.PostAsJsonAsync("/api/event-types", new { name = "" });
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    private async Task<EventTypeResponse> CreateAsync()
    {
        var response =
            await _client.PostAsJsonAsync("/api/event-types", new CreateEventTypeRequest { Name = "Lifecycle" });
        return (await response.Content.ReadFromJsonAsync<EventTypeResponse>())!;
    }

    [OneTimeTearDown]
    public async Task OneTimeTearDown()
    {
        _client.Dispose();
        await _factory.DisposeAsync();
        await _postgres.DisposeAsync();
    }
}
