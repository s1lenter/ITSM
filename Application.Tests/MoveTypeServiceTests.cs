using Application.Common.Results;
using Application.DTOs.MoveTypes;
using Application.Features.MoveTypes;
using Application.Interfaces.Repositories;
using Domain.Entities;
using FluentAssertions;
using Moq;

namespace Application.Tests;

[TestFixture]
public sealed class MoveTypeServiceTests
{
    private Mock<IMoveTypeRepository> _repository = null!;
    private MoveTypeService _service = null!;

    [SetUp]
    public void SetUp()
    {
        _repository = new Mock<IMoveTypeRepository>();
        _service = new MoveTypeService(_repository.Object);
    }

    [Test]
    public async Task Should_CreateMoveType()
    {
        var result =
            await _service.CreateAsync(new CreateMoveTypeRequest { Name = "Transfer" }, CancellationToken.None);
        result.Name.Should().Be("Transfer");
        _repository.Verify(x => x.AddAsync(It.Is<MoveType>(m => m.Name == "Transfer"), CancellationToken.None),
            Times.Once);
    }

    [Test]
    public async Task Should_ReturnNotFound_WhenMoveTypeDoesNotExist()
    {
        var result = await _service.GetByIdAsync(Guid.NewGuid(), CancellationToken.None);
        result.Error.Should().Be(Error.NotFound);
    }

    [Test]
    public async Task Should_UpdateMoveType_WhenFound()
    {
        var entity = new MoveType { Name = "Old" };
        _repository.Setup(x => x.GetByIdAsync(entity.Id, CancellationToken.None)).ReturnsAsync(entity);
        var result = await _service.UpdateAsync(entity.Id, new UpdateMoveTypeRequest { Name = "New" },
            CancellationToken.None);
        result.Value!.Name.Should().Be("New");
        _repository.Verify(x => x.UpdateAsync(entity, CancellationToken.None), Times.Once);
    }

    [Test]
    public async Task Should_DeleteMoveType_WhenFound()
    {
        var entity = new MoveType { Name = "Transfer" };
        _repository.Setup(x => x.GetByIdAsync(entity.Id, CancellationToken.None)).ReturnsAsync(entity);
        var result = await _service.DeleteAsync(entity.Id, CancellationToken.None);
        result.IsSuccess.Should().BeTrue();
        _repository.Verify(x => x.DeleteAsync(entity, CancellationToken.None), Times.Once);
    }
}
