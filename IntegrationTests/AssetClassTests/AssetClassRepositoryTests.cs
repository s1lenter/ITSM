using Application.Interfaces.Repositories;
using Domain.Entities;
using FluentAssertions;
using Infrastructure.Persistence;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace IntegrationTests;

[TestFixture]
[NonParallelizable]
public sealed class AssetClassRepositoryTests
{
    private PostgreSqlTestFixture _postgres = null!;
    private DbContextOptions<ApplicationDbContext> _options = null!;
    private ApplicationDbContext _dbContext = null!;
    private IAssetClassRepository _repository = null!;

    [OneTimeSetUp]
    public async Task OneTimeSetUp()
    {
        _postgres = new PostgreSqlTestFixture();
        await _postgres.StartAsync();

        _options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseNpgsql(_postgres.ConnectionString).Options;

        await using var migrationContext = new ApplicationDbContext(_options);
        await migrationContext.Database.MigrateAsync();
    }

    [SetUp]
    public async Task SetUp()
    {
        _dbContext = new ApplicationDbContext(_options);
        await _dbContext.Database.ExecuteSqlRawAsync("TRUNCATE TABLE \"AssetClasses\" RESTART IDENTITY CASCADE");
        _repository = new AssetClassRepository(_dbContext);
    }

    [Test]
    public async Task Should_AddAssetClass_WhenValidEntity()
    {
        var assetClass = new AssetClass { Name = "Laptop" };

        await _repository.AddAsync(assetClass, CancellationToken.None);

        assetClass.Id.Should().BePositive();
        var saved = await _dbContext.AssetClasses.AsNoTracking().SingleAsync(x => x.Id == assetClass.Id);
        saved.Name.Should().Be("Laptop");
    }

    [Test]
    public async Task Should_ReturnAssetClasses_OrderedByName()
    {
        await _repository.AddAsync(new AssetClass { Name = "Zeta" }, CancellationToken.None);
        await _repository.AddAsync(new AssetClass { Name = "Alpha" }, CancellationToken.None);

        var result = await _repository.GetAllAsync(CancellationToken.None);

        result.Select(x => x.Name).Should().ContainInOrder("Alpha", "Zeta");
    }

    [Test]
    public async Task Should_ReturnEmptyList_WhenNoAssetClassesExist()
    {
        var result = await _repository.GetAllAsync(CancellationToken.None);

        result.Should().BeEmpty();
    }

    [Test]
    public async Task Should_ReturnAssetClass_WhenIdExists()
    {
        var expected = new AssetClass { Name = "Server" };
        await _repository.AddAsync(expected, CancellationToken.None);

        var actual = await _repository.GetByIdAsync(expected.Id, CancellationToken.None);

        actual.Should().NotBeNull();
        actual!.Id.Should().Be(expected.Id);
        actual.Name.Should().Be(expected.Name);
    }

    [Test]
    public async Task Should_ReturnNull_WhenIdDoesNotExist()
    {
        var result = await _repository.GetByIdAsync(long.MaxValue, CancellationToken.None);

        result.Should().BeNull();
    }

    [Test]
    public async Task Should_UpdateAssetClass_WhenEntityExists()
    {
        var assetClass = new AssetClass { Name = "Before" };
        await _repository.AddAsync(assetClass, CancellationToken.None);
        assetClass.Name = "After";

        await _repository.UpdateAsync(assetClass, CancellationToken.None);

        var saved = await _dbContext.AssetClasses.AsNoTracking().SingleAsync(x => x.Id == assetClass.Id);
        saved.Name.Should().Be("After");
    }

    [Test]
    public async Task Should_DeleteAssetClass_WhenEntityIsNotReferenced()
    {
        var assetClass = new AssetClass { Name = "Disposable" };
        await _repository.AddAsync(assetClass, CancellationToken.None);

        await _repository.DeleteAsync(assetClass, CancellationToken.None);

        (await _dbContext.AssetClasses.AsNoTracking().AnyAsync(x => x.Id == assetClass.Id)).Should().BeFalse();
    }

    [TearDown]
    public async Task TearDown() => await _dbContext.DisposeAsync();

    [OneTimeTearDown]
    public async Task OneTimeTearDown() => await _postgres.DisposeAsync();
}
