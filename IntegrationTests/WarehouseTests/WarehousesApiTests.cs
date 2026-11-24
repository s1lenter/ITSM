using System.Net;
using System.Net.Http.Json;
using API;
using Application.DTOs.Warehouses;
using FluentAssertions;
using Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace IntegrationTests;

[TestFixture, NonParallelizable]
public sealed class WarehousesApiTests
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
        await db.Database.ExecuteSqlRawAsync("TRUNCATE TABLE \"Warehouses\" RESTART IDENTITY CASCADE");
    }

    [Test]
    public async Task Should_CompleteWarehouseCrud()
    {
        var post = await _client.PostAsJsonAsync("/api/warehouses", new CreateWarehouseRequest { Name = "Main" });
        post.StatusCode.Should().Be(HttpStatusCode.Created);

        var created = await post.Content.ReadFromJsonAsync<WarehouseResponse>();
        created.Should().NotBeNull();
        created!.Name.Should().Be("Main");

        var get = await _client.GetFromJsonAsync<WarehouseResponse>($"/api/warehouses/{created.Id}");
        get!.Name.Should().Be("Main");

        var put = await _client.PutAsJsonAsync($"/api/warehouses/{created.Id}",
            new UpdateWarehouseRequest { Name = "Updated" });
        put.StatusCode.Should().Be(HttpStatusCode.OK);

        var updated = await put.Content.ReadFromJsonAsync<WarehouseResponse>();
        updated!.Name.Should().Be("Updated");

        var delete = await _client.DeleteAsync($"/api/warehouses/{created.Id}");
        delete.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    [Test]
    public async Task Should_ReturnEmptyList_WhenNoWarehousesExist()
    {
        var result = await _client.GetFromJsonAsync<WarehouseResponse[]>("/api/warehouses");
        result.Should().BeEmpty();
    }

    [Test]
    public async Task Should_ReturnNotFound_WhenWarehouseDoesNotExist()
    {
        var id = Guid.NewGuid();
        var result = await _client.GetAsync($"/api/warehouses/{id}");
        result.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Test]
    public async Task Should_RejectWarehouse_WhenNameMissingOrTooLong()
    {
        var missing = await _client.PostAsJsonAsync("/api/warehouses", new { name = "" });
        missing.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var tooLong = await _client.PostAsJsonAsync("/api/warehouses", new { name = new string('x', 151) });
        tooLong.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [OneTimeTearDown]
    public async Task OneTimeTearDown()
    {
        _client.Dispose();
        await _factory.DisposeAsync();
        await _postgres.DisposeAsync();
    }
}
