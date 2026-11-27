using Application.Interfaces.Repositories;
using Domain.Entities;
using FluentAssertions;
using Infrastructure.Persistence;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace IntegrationTests.EventTypeTests;

[TestFixture, NonParallelizable]
public sealed class EventTypeRepositoryTests
{
    private PostgreSqlTestFixture _postgres = null!;
    private DbContextOptions<ApplicationDbContext> _options = null!;
    private ApplicationDbContext _db = null!;
    private IEventTypeRepository _repository = null!;

    [OneTimeSetUp]
    public async Task OneTimeSetUp()
    {
        _postgres = new PostgreSqlTestFixture();
        await _postgres.StartAsync();
        _options = new DbContextOptionsBuilder<ApplicationDbContext>().UseNpgsql(_postgres.ConnectionString).Options;
        await using var migrationDb = new ApplicationDbContext(_options);
        await migrationDb.Database.MigrateAsync();
    }

    [SetUp]
    public async Task SetUp()
    {
        _db = new ApplicationDbContext(_options);
        await _db.Database.ExecuteSqlRawAsync("TRUNCATE TABLE \"EventTypes\" RESTART IDENTITY CASCADE");
        _repository = new EventTypeRepository(_db);
    }

    [Test]
    public async Task Should_AddAndReadEventType()
    {
        var entity = new EventType { Name = "Lifecycle" };
        await _repository.AddAsync(entity, CancellationToken.None);
        var result = await _repository.GetByIdAsync(entity.Id, CancellationToken.None);
        result.Should().NotBeNull();
        result!.Name.Should().Be("Lifecycle");
    }

    [Test]
    public async Task Should_UpdateEventType()
    {
        var entity = new EventType { Name = "Old" };
        await _repository.AddAsync(entity, CancellationToken.None);
        entity.Name = "New";
        await _repository.UpdateAsync(entity, CancellationToken.None);
        var result = await _db.EventTypes.AsNoTracking().SingleAsync(x => x.Id == entity.Id);
        result.Name.Should().Be("New");
    }

    [Test]
    public async Task Should_DeleteEventType()
    {
        var entity = new EventType { Name = "Lifecycle" };
        await _repository.AddAsync(entity, CancellationToken.None);
        await _repository.DeleteAsync(entity, CancellationToken.None);
        var exists = await _db.EventTypes.AnyAsync(x => x.Id == entity.Id);
        exists.Should().BeFalse();
    }

    [TearDown]
    public async Task TearDown() => await _db.DisposeAsync();

    [OneTimeTearDown]
    public async Task OneTimeTearDown() => await _postgres.DisposeAsync();
}
