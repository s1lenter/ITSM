using Application.Interfaces.Repositories;
using Domain.Entities;
using FluentAssertions;
using Infrastructure.Persistence;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace IntegrationTests.DepartmentTests;

[TestFixture, NonParallelizable]
public sealed class DepartmentRepositoryTests
{
    private PostgreSqlTestFixture _postgres = null!;
    private DbContextOptions<ApplicationDbContext> _options = null!;
    private ApplicationDbContext _db = null!;
    private IDepartmentRepository _repository = null!;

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
        await _db.Database.ExecuteSqlRawAsync("TRUNCATE TABLE \"Departments\" RESTART IDENTITY CASCADE");
        _repository = new DepartmentRepository(_db);
    }

    [Test]
    public async Task Should_AddAndReadDepartment()
    {
        var entity = new Department { Name = "IT" };
        await _repository.AddAsync(entity, CancellationToken.None);
        var result = await _repository.GetByIdAsync(entity.Id, CancellationToken.None);
        result.Should().NotBeNull();
        result!.Name.Should().Be("IT");
    }

    [Test]
    public async Task Should_UpdateDepartment()
    {
        var entity = new Department { Name = "Old" };
        await _repository.AddAsync(entity, CancellationToken.None);
        entity.Name = "New";
        await _repository.UpdateAsync(entity, CancellationToken.None);
        var result = await _db.Departments.AsNoTracking().SingleAsync(x => x.Id == entity.Id);
        result.Name.Should().Be("New");
    }

    [Test]
    public async Task Should_DeleteDepartment()
    {
        var entity = new Department { Name = "IT" };
        await _repository.AddAsync(entity, CancellationToken.None);
        await _repository.DeleteAsync(entity, CancellationToken.None);
        var exists = await _db.Departments.AnyAsync(x => x.Id == entity.Id);
        exists.Should().BeFalse();
    }

    [TearDown]
    public async Task TearDown() => await _db.DisposeAsync();

    [OneTimeTearDown]
    public async Task OneTimeTearDown() => await _postgres.DisposeAsync();
}
