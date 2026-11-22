using Application.Interfaces.Repositories;
using Domain.Entities;
using FluentAssertions;
using Infrastructure.Persistence;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace IntegrationTests;

[TestFixture, NonParallelizable]
public sealed class StageRepositoryTests
{
    private PostgreSqlTestFixture _pg = null!;
    private DbContextOptions<ApplicationDbContext> _options = null!;
    private ApplicationDbContext _db = null!;
    private IStageRepository _repo = null!;

    [OneTimeSetUp]
    public async Task OneTimeSetUp()
    {
        _pg = new PostgreSqlTestFixture();
        await _pg.StartAsync();
        _options = new DbContextOptionsBuilder<ApplicationDbContext>().UseNpgsql(_pg.ConnectionString).Options;
        await using var ctx = new ApplicationDbContext(_options);
        await ctx.Database.MigrateAsync();
    }

    [SetUp]
    public async Task SetUp()
    {
        _db = new ApplicationDbContext(_options);
        await _db.Database.ExecuteSqlRawAsync("TRUNCATE TABLE \"Stages\" RESTART IDENTITY CASCADE");
        _repo = new StageRepository(_db);
    }

    [Test]
    public async Task Should_AddStage_AndSaveGeneratedId()
    {
        var stage = new Stage { Name = "Purchased" };

        await _repo.AddAsync(stage, CancellationToken.None);

        stage.Id.Should().BePositive();
        (await _db.Stages.AsNoTracking().SingleAsync(x => x.Id == stage.Id)).Name.Should().Be("Purchased");
    }

    [Test]
    public async Task Should_ReturnStages_OrderedByName()
    {
        await _repo.AddAsync(new Stage { Name = "Warehouse" }, CancellationToken.None);
        await _repo.AddAsync(new Stage { Name = "Purchased" }, CancellationToken.None);

        var result = await _repo.GetAllAsync(CancellationToken.None);

        result.Select(x => x.Name).Should()
            .ContainInOrder("Purchased", "Warehouse");
    }

    [Test]
    public async Task Should_ReturnEmptyList_WhenNoStagesExist()
    {
        var result = await _repo.GetAllAsync(CancellationToken.None);
        result.Should().BeEmpty();
    }

    [Test]
    public async Task Should_ReturnStage_WhenIdExists()
    {
        var stage = new Stage { Name = "In use" };
        await _repo.AddAsync(stage, CancellationToken.None);

        var result = await _repo.GetByIdAsync(stage.Id, CancellationToken.None);

        result.Should().NotBeNull();
        result.Name.Should().Be(stage.Name);
    }

    [Test]
    public async Task Should_ReturnNull_WhenIdDoesNotExist()
    {
        var result = await _repo.GetByIdAsync(long.MaxValue, CancellationToken.None);
        result.Should().BeNull();
    }

    [Test]
    public async Task Should_UpdateStage_WhenItExists()
    {
        var stage = new Stage { Name = "Old" };
        await _repo.AddAsync(stage, CancellationToken.None);
        stage.Name = "New";

        await _repo.UpdateAsync(stage, CancellationToken.None);
        var result = await _db.Stages.AsNoTracking().SingleAsync(x => x.Id == stage.Id);

        result.Name.Should().Be("New");
    }

    [Test]
    public async Task Should_DeleteStage_WhenItExists()
    {
        var stage = new Stage { Name = "Remove" };
        await _repo.AddAsync(stage, CancellationToken.None);

        await _repo.DeleteAsync(stage, CancellationToken.None);
        var result = await _db.Stages.AsNoTracking().AnyAsync(x => x.Id == stage.Id);

        result.Should().BeFalse();
    }

    [TearDown]
    public async Task TearDown() => await _db.DisposeAsync();

    [OneTimeTearDown]
    public async Task OneTimeTearDown() => await _pg.DisposeAsync();
}
