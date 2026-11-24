using Application.Common.Results;
using Application.DTOs.Warehouses;
using Application.Features.Warehouses;
using Application.Interfaces.Repositories;
using Domain.Entities;
using FluentAssertions;
using Moq;

namespace Application.Tests;

[TestFixture]
public sealed class WarehouseServiceTests
{
    private Mock<IWarehouseRepository> _repository = null!;
    private WarehouseService _service = null!;

    [SetUp]
    public void SetUp()
    {
        _repository = new Mock<IWarehouseRepository>();
        _service = new WarehouseService(_repository.Object);
    }

    [Test]
    public async Task Should_CreateWarehouse()
    {
        var result = await _service.CreateAsync(new CreateWarehouseRequest { Name = "Main" }, CancellationToken.None);
        result.Name.Should().Be("Main");
        _repository.Verify(x =>
                x.AddAsync(It.Is<Warehouse>(w => w.Name == "Main"), CancellationToken.None), Times.Once);
    }

    [Test]
    public async Task Should_ReturnNotFound_WhenWarehouseIsMissing()
    {
        var id = Guid.NewGuid();
        _repository.Setup(x => x.GetByIdAsync(id, CancellationToken.None)).ReturnsAsync((Warehouse?)null);

        var result = await _service.GetByIdAsync(id, CancellationToken.None);
        result.Error.Should().Be(Error.NotFound);
    }

    [Test]
    public async Task Should_UpdateWarehouse_WhenFound()
    {
        var entity = new Warehouse { Name = "Old" };
        _repository.Setup(x => x.GetByIdAsync(entity.Id, CancellationToken.None)).ReturnsAsync(entity);

        var result = await _service.UpdateAsync(entity.Id, new UpdateWarehouseRequest { Name = "New" },
            CancellationToken.None);
        result.Value!.Name.Should().Be("New");
        _repository.Verify(x => x.UpdateAsync(entity, CancellationToken.None), Times.Once);
    }

    [Test]
    public async Task Should_DeleteWarehouse_WhenFound()
    {
        var entity = new Warehouse { Name = "Main" };
        _repository.Setup(x => x.GetByIdAsync(entity.Id, CancellationToken.None)).ReturnsAsync(entity);

        var result = await _service.DeleteAsync(entity.Id, CancellationToken.None);
        result.IsSuccess.Should().BeTrue();
        _repository.Verify(x => x.DeleteAsync(entity, CancellationToken.None), Times.Once);
    }
}
