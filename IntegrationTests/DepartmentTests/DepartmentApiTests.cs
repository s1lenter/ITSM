using System.Net;
using System.Net.Http.Json;
using API;
using Application.DTOs.Departments;
using FluentAssertions;
using Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace IntegrationTests.DepartmentTests;

[TestFixture, NonParallelizable]
public sealed class DepartmentApiTests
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
        await db.Database.ExecuteSqlRawAsync("TRUNCATE TABLE \"Departments\" RESTART IDENTITY CASCADE");
    }

    [Test]
    public async Task Should_CreateDepartment_AndReturnIt()
    {
        var response = await _client.PostAsJsonAsync("/api/departments", new CreateDepartmentRequest { Name = "IT" });
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var result = await response.Content.ReadFromJsonAsync<DepartmentResponse>();
        result.Should().NotBeNull();
        result!.Name.Should().Be("IT");
    }

    [Test]
    public async Task Should_ReturnDepartmentList()
    {
        await _client.PostAsJsonAsync("/api/departments", new CreateDepartmentRequest { Name = "IT" });
        var result = await _client.GetFromJsonAsync<DepartmentResponse[]>("/api/departments");
        result.Should().ContainSingle(x => x.Name == "IT");
    }

    [Test]
    public async Task Should_ReturnNotFound_ForMissingDepartment()
    {
        var result = await _client.GetAsync("/api/departments/999999");
        result.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Test]
    public async Task Should_UpdateDepartment()
    {
        var created = await CreateAsync();
        var response = await _client.PutAsJsonAsync($"/api/departments/{created.Id}",
            new UpdateDepartmentRequest { Name = "Updated" });
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<DepartmentResponse>();
        result!.Name.Should().Be("Updated");
    }

    [Test]
    public async Task Should_DeleteDepartment()
    {
        var created = await CreateAsync();
        var response = await _client.DeleteAsync($"/api/departments/{created.Id}");
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    [Test]
    public async Task Should_RejectDepartment_WhenNameIsEmpty()
    {
        var response = await _client.PostAsJsonAsync("/api/departments", new { name = "" });
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    private async Task<DepartmentResponse> CreateAsync()
    {
        var response = await _client.PostAsJsonAsync("/api/departments", new CreateDepartmentRequest { Name = "IT" });
        return (await response.Content.ReadFromJsonAsync<DepartmentResponse>())!;
    }

    [OneTimeTearDown]
    public async Task OneTimeTearDown()
    {
        _client.Dispose();
        await _factory.DisposeAsync();
        await _postgres.DisposeAsync();
    }
}
