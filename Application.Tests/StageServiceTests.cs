using Application.Common.Results;
using Application.DTOs.Stages;
using Application.Features.Stages;
using Application.Interfaces.Repositories;
using Domain.Entities;
using FluentAssertions;
using Moq;
namespace Application.Tests;
[TestFixture]
public sealed class StageServiceTests
{
    private Mock<IStageRepository> _repo = null!;
    private StageService _service = null!;

    [SetUp]
    public void SetUp()
    {
        _repo = new Mock<IStageRepository>();
        _service = new StageService(_repo.Object);
    }

    [Test]
    public async Task Should_ReturnStages_WhenAnyExist()
    {
        var data = new[] { new Stage { Name = "Purchased" }, new Stage { Name = "In operation" } };
        _repo.Setup(x => x.GetAllAsync(CancellationToken.None)).ReturnsAsync(data);

        var r = await _service.GetAllAsync(CancellationToken.None);

        r.Select(x => x.Name).Should().ContainInOrder("Purchased", "In operation");
    }

    [Test]
    public async Task Should_ReturnEmptyList_WhenNoneExist()
    {
        _repo.Setup(x => x.GetAllAsync(CancellationToken.None)).ReturnsAsync(Array.Empty<Stage>());

        var result = await _service.GetAllAsync(CancellationToken.None);
        result.Should().BeEmpty();
    }

    [Test]
    public async Task Should_ReturnStage_WhenFound()
    {
        var s = new Stage { Name = "Purchased" };
        _repo.Setup(x => x.GetByIdAsync(s.Id, CancellationToken.None)).ReturnsAsync(s);

        var result = await _service.GetByIdAsync(s.Id, CancellationToken.None);
        result.Value.Should().BeEquivalentTo(new StageResponse { Id = s.Id, Name = "Purchased" });
    }

    [Test]
    public async Task Should_ReturnNotFound_WhenStageMissing()
    {
        _repo.Setup(x => x.GetByIdAsync(50, CancellationToken.None)).ReturnsAsync((Stage?)null);

        var result = await _service.GetByIdAsync(50, CancellationToken.None);
        result.Error.Should().Be(Error.NotFound);
    }

    [Test]
    public async Task Should_CreateStage()
    {
        var result = await _service.CreateAsync(new CreateStageRequest { Name = "Purchased" }, CancellationToken.None);
        result.Name.Should().Be("Purchased");
        _repo.Verify(x => x.AddAsync(It.Is<Stage>(s => s.Name == "Purchased"), CancellationToken.None), Times.Once);
    }

    [Test]
    public async Task Should_UpdateStage_WhenFound()
    {
        var stage = new Stage { Name = "Purchased" };
        _repo.Setup(x => x.GetByIdAsync(stage.Id, CancellationToken.None)).ReturnsAsync(stage);

        var result = await _service.UpdateAsync(stage.Id, new UpdateStageRequest { Name = "In operation" }, CancellationToken.None);

        result.Value!.Name.Should().Be("In operation");
        _repo.Verify(x => x.UpdateAsync(stage, CancellationToken.None), Times.Once);
    }

    [Test]
    public async Task Should_NotUpdateStage_WhenMissing()
    {
        _repo.Setup(x => x.GetByIdAsync(50, CancellationToken.None)).ReturnsAsync((Stage?)null);

        var result = await _service.UpdateAsync(50, new UpdateStageRequest { Name = "In operation" }, CancellationToken.None);

        result.Error.Should().Be(Error.NotFound);
        _repo.Verify(x => x.UpdateAsync(It.IsAny<Stage>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Test]
    public async Task Should_DeleteStage_WhenFound()
    {
        var stage = new Stage { Name = "Purchased" };
        _repo.Setup(x => x.GetByIdAsync(stage.Id, CancellationToken.None)).ReturnsAsync(stage);

        var result = await _service.DeleteAsync(stage.Id, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        _repo.Verify(x => x.DeleteAsync(stage, CancellationToken.None), Times.Once);
    }

    [Test]
    public async Task Should_NotDeleteStage_WhenMissing()
    {
        _repo.Setup(x => x.GetByIdAsync(50, CancellationToken.None)).ReturnsAsync((Stage?)null);

        var result = await _service.DeleteAsync(50, CancellationToken.None);

        result.Error.Should().Be(Error.NotFound);
        _repo.Verify(x => x.DeleteAsync(It.IsAny<Stage>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Test]
    public async Task Should_PropagateRepositoryFailure_WhenCreating()
    {
        _repo.Setup(x => x.AddAsync(It.IsAny<Stage>(), CancellationToken.None))
            .ThrowsAsync(new InvalidOperationException("db failure"));
        var act = () => _service.CreateAsync(new CreateStageRequest { Name = "Purchased" }, CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("db failure");
    }
}
