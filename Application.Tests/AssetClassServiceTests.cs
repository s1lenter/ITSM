using Application.Common.Results;
using Application.DTOs.AssetClasses;
using Application.Features.AssetClasses;
using Application.Interfaces.Repositories;
using Domain.Entities;
using FluentAssertions;
using Moq;

namespace Application.Tests;

[TestFixture]
public class AssetClassServiceTests
{
    private Mock<IAssetClassRepository> _repository = null!;
    private AssetClassService _service = null!;

    [SetUp]
    public void SetUp()
    {
        _repository = new Mock<IAssetClassRepository>();
        _service = new AssetClassService(_repository.Object);
    }

    [Test]
    public async Task Should_GetAll_ReturnsItems()
    {
        var entities = new[] { new AssetClass { Name = "Laptop" }, new AssetClass { Name = "Monitor" } };
        _repository.Setup(x => x.GetAllAsync(CancellationToken.None)).ReturnsAsync(entities);

        var result = await _service.GetAllAsync(CancellationToken.None);

        result.Should().HaveCount(2);
        result.Select(x => x.Name).Should().ContainInOrder("Laptop", "Monitor");

        _repository.Setup(x => x.GetAllAsync(CancellationToken.None)).ReturnsAsync(Array.Empty<AssetClass>());
        (await _service.GetAllAsync(CancellationToken.None)).Should().BeEmpty();
    }

    [Test]
    public async Task Should_GetAll_ReturnsEmptyList()
    {
        _repository.Setup(x => x.GetAllAsync(CancellationToken.None))
            .ReturnsAsync(Array.Empty<AssetClass>());

        var result = await _service.GetAllAsync(CancellationToken.None);

        result.Should().BeEmpty();
    }

    [Test]
    public async Task Should_GetById_ReturnsItem_WhenFound()
    {
        var entity = new AssetClass { Name = "Laptop" };
        _repository.Setup(x => x.GetByIdAsync(entity.Id, CancellationToken.None)).ReturnsAsync(entity);

        var result = await _service.GetByIdAsync(entity.Id, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().BeEquivalentTo(new AssetClassResponse { Id = entity.Id, Name = entity.Name });
    }

    [Test]
    public async Task Should_GetById_ReturnsNotFound_WhenMissing()
    {
        _repository.Setup(x => x.GetByIdAsync(42, CancellationToken.None)).ReturnsAsync((AssetClass?)null);

        var result = await _service.GetByIdAsync(42, CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(Error.NotFound);
    }

    [Test]
    public async Task Should_Create_PersistsAndReturnsCreatedEntity()
    {
        _repository.Setup(x => x.AddAsync(It.IsAny<AssetClass>(), CancellationToken.None))
            .Returns(Task.CompletedTask);

        var result = await _service.CreateAsync(new CreateAssetClassRequest { Name = "Laptop" }, CancellationToken.None);

        result.Name.Should().Be("Laptop");
        _repository.Verify(x => x.AddAsync(It.Is<AssetClass>(a => a.Name == "Laptop"), CancellationToken.None), Times.Once);
    }

    [Test]
    public async Task Should_Update_ReturnsNotFound_AndDoesNotPersist_WhenMissing()
    {
        _repository.Setup(x => x.GetByIdAsync(99, CancellationToken.None)).ReturnsAsync((AssetClass?)null);

        var result = await _service.UpdateAsync(99, new UpdateAssetClassRequest { Name = "Updated" }, CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(Error.NotFound);
        _repository.Verify(x => x.UpdateAsync(It.IsAny<AssetClass>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Test]
    public async Task Should_Update_ChangesAndPersistsName_WhenFound()
    {
        var entity = new AssetClass { Name = "Old" };
        _repository.Setup(x => x.GetByIdAsync(entity.Id, CancellationToken.None)).ReturnsAsync(entity);

        var result = await _service.UpdateAsync(entity.Id, new UpdateAssetClassRequest { Name = "New" }, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Name.Should().Be("New");
        _repository.Verify(x => x.UpdateAsync(entity, CancellationToken.None), Times.Once);
    }

    [Test]
    public async Task Should_Delete_ReturnsNotFound_WhenMissing()
    {
        _repository.Setup(x => x.GetByIdAsync(8, CancellationToken.None)).ReturnsAsync((AssetClass?)null);

        var result = await _service.DeleteAsync(8, CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(Error.NotFound);
        _repository.Verify(x => x.DeleteAsync(It.IsAny<AssetClass>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Test]
    public async Task Should_Delete_DeletesEntity_WhenFound()
    {
        var entity = new AssetClass { Name = "Laptop" };
        _repository.Setup(x => x.GetByIdAsync(entity.Id, CancellationToken.None)).ReturnsAsync(entity);

        var result = await _service.DeleteAsync(entity.Id, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        _repository.Verify(x => x.DeleteAsync(entity, CancellationToken.None), Times.Once);
    }

    [Test]
    public async Task Should_Create_PropagatesRepositoryFailure()
    {
        _repository.Setup(x => x.AddAsync(It.IsAny<AssetClass>(), CancellationToken.None))
            .ThrowsAsync(new InvalidOperationException("database unavailable"));

        var act = () => _service.CreateAsync(new CreateAssetClassRequest { Name = "Laptop" }, CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("database unavailable");
    }
}
