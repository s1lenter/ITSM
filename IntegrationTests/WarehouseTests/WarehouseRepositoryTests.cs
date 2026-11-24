using Application.Interfaces.Repositories;
using Domain.Entities;
using FluentAssertions;
using Infrastructure.Persistence;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace IntegrationTests;

[TestFixture, NonParallelizable]
public sealed class WarehouseRepositoryTests
{
    private PostgreSqlTestFixture _postgres = null!;
    private DbContextOptions<ApplicationDbContext> _options = null!;
    private ApplicationDbContext _db = null!;
    private IWarehouseRepository _repository = null!;

    [OneTimeSetUp]
    public async Task OneTimeSetUp()
    {
        _postgres = new PostgreSqlTestFixture();
        await _postgres.StartAsync();
        _options = new DbContextOptionsBuilder<ApplicationDbContext>().UseNpgsql(_postgres.ConnectionString).Options;
        await using var migrationContext = new ApplicationDbContext(_options);
        await migrationContext.Database.MigrateAsync();
    }

    [SetUp]
    public async Task SetUp()
    {
        _db = new ApplicationDbContext(_options);
        await _db.Database.ExecuteSqlRawAsync("TRUNCATE TABLE \"Warehouses\" RESTART IDENTITY CASCADE");
        _repository = new WarehouseRepository(_db);
    }

    [Test]
    public async Task Should_AddAndReadWarehouse()
    {
        var warehouse = new Warehouse { Name = "Main" };
        await _repository.AddAsync(warehouse, CancellationToken.None);
        var result = await _db.Warehouses.AsNoTracking().SingleAsync(x => x.Id == warehouse.Id);
        result.Name.Should().Be("Main");
    }

    [Test]
    public async Task Should_ReturnEmptyWarehouseList_WhenTableIsEmpty()
    {
        var result = await _repository.GetAllAsync(CancellationToken.None);
        result.Should().BeEmpty();
    }

    [Test]
    public async Task Should_UpdateAndDeleteWarehouse()
    {
        var warehouse = new Warehouse { Name = "Sklad1" };
        await _repository.AddAsync(warehouse, CancellationToken.None);
        warehouse.Name = "Sklad2";
        await _repository.UpdateAsync(warehouse, CancellationToken.None);

        var updated = await _db.Warehouses.AsNoTracking().SingleAsync(x => x.Id == warehouse.Id);
        updated.Name.Should().Be("Sklad2");
        await _repository.DeleteAsync(warehouse, CancellationToken.None);

        var exists = await _db.Warehouses.AnyAsync(x => x.Id == warehouse.Id);
        exists.Should().BeFalse();
    }

    [TearDown]
    public async Task TearDown() => await _db.DisposeAsync();

    [OneTimeTearDown]
    public async Task OneTimeTearDown() => await _postgres.DisposeAsync();
}
