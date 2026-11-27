using Application.Interfaces.Repositories;
using Domain.Entities;
using FluentAssertions;
using Infrastructure.Persistence;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace IntegrationTests.MoveTypeTests;

[TestFixture, NonParallelizable]
public sealed class MoveTypeRepositoryTests
{
    private PostgreSqlTestFixture _postgres = null!;
    private DbContextOptions<ApplicationDbContext> _options = null!;
    private ApplicationDbContext _db = null!;
    private IMoveTypeRepository _repository = null!;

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
        await _db.Database.ExecuteSqlRawAsync("TRUNCATE TABLE \"MoveTypes\" CASCADE");
        _repository = new MoveTypeRepository(_db);
    }

    [Test]
    public async Task Should_AddAndReadMoveType()
    {
        var entity = new MoveType { Name = "Transfer" };
        await _repository.AddAsync(entity, CancellationToken.None);
        var result = await _repository.GetByIdAsync(entity.Id, CancellationToken.None);
        result.Should().NotBeNull();
        result!.Name.Should().Be("Transfer");
    }

    [Test]
    public async Task Should_UpdateMoveType()
    {
        var entity = new MoveType { Name = "Old" };
        await _repository.AddAsync(entity, CancellationToken.None);
        entity.Name = "New";
        await _repository.UpdateAsync(entity, CancellationToken.None);
        var result = await _db.MoveTypes.AsNoTracking().SingleAsync(x => x.Id == entity.Id);
        result.Name.Should().Be("New");
    }

    [Test]
    public async Task Should_DeleteMoveType()
    {
        var entity = new MoveType { Name = "Transfer" };
        await _repository.AddAsync(entity, CancellationToken.None);
        await _repository.DeleteAsync(entity, CancellationToken.None);
        var exists = await _db.MoveTypes.AnyAsync(x => x.Id == entity.Id);
        exists.Should().BeFalse();
    }

    [TearDown]
    public async Task TearDown() => await _db.DisposeAsync();

    [OneTimeTearDown]
    public async Task OneTimeTearDown() => await _postgres.DisposeAsync();
}
