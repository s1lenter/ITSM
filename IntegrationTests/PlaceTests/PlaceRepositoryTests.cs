using Application.Interfaces.Repositories;
using Domain.Entities;
using FluentAssertions;
using Infrastructure.Persistence;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace IntegrationTests;

[TestFixture, NonParallelizable]
public sealed class PlaceRepositoryTests
{
    private PostgreSqlTestFixture _postgres = null!;
    private DbContextOptions<ApplicationDbContext> _options = null!;
    private ApplicationDbContext _db = null!;
    private IPlaceRepository _repository = null!;

    [OneTimeSetUp]
    public async Task OneTimeSetUp()
    {
        _postgres = new PostgreSqlTestFixture();
        await _postgres.StartAsync();
        _options = new DbContextOptionsBuilder<ApplicationDbContext>().UseNpgsql(_postgres.ConnectionString).Options;
        await using var context = new ApplicationDbContext(_options);
        await context.Database.MigrateAsync();
    }

    [SetUp]
    public async Task SetUp()
    {
        _db = new ApplicationDbContext(_options);
        await _db.Database.ExecuteSqlRawAsync("TRUNCATE TABLE \"Places\" RESTART IDENTITY CASCADE");
        _repository = new PlaceRepository(_db);
    }

    [Test]
    public async Task Should_AddAndGetPlace()
    {
        var place = new Place { Name = "Office" };
        await _repository.AddAsync(place, CancellationToken.None);
        var result = await _repository.GetByIdAsync(place.Id, CancellationToken.None);
        result.Should().NotBeNull();
        result!.Name.Should().Be("Office");
    }

    [Test]
    public async Task Should_ReturnEmptyList_WhenNoPlacesExist()
    {
        var result = await _repository.GetAllAsync(CancellationToken.None);
        result.Should().BeEmpty();
    }

    [Test]
    public async Task Should_UpdatePlace_WhenExists()
    {
        var place = new Place { Name = "Old" };
        await _repository.AddAsync(place, CancellationToken.None);
        place.Name = "New";
        await _repository.UpdateAsync(place, CancellationToken.None);
        var result = await _db.Places.AsNoTracking().SingleAsync(x => x.Id == place.Id);
        result.Name.Should().Be("New");
    }

    [Test]
    public async Task Should_DeletePlace_WhenExists()
    {
        var place = new Place { Name = "Office" };
        await _repository.AddAsync(place, CancellationToken.None);
        await _repository.DeleteAsync(place, CancellationToken.None);
        var exists = await _db.Places.AnyAsync(x => x.Id == place.Id);
        exists.Should().BeFalse();
    }

    [TearDown]
    public async Task TearDown() => await _db.DisposeAsync();

    [OneTimeTearDown]
    public async Task OneTimeTearDown() => await _postgres.DisposeAsync();
}
