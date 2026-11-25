using Application.Common.Results;
using Application.DTOs.Places;
using Application.Features.Places;
using Application.Interfaces.Repositories;
using Domain.Entities;
using FluentAssertions;
using Moq;

namespace Application.Tests;

[TestFixture]
public sealed class PlaceServiceTests
{
    private Mock<IPlaceRepository> _repository = null!;
    private PlaceService _service = null!;

    [SetUp]
    public void SetUp()
    {
        _repository = new Mock<IPlaceRepository>();
        _service = new PlaceService(_repository.Object);
    }

    [Test]
    public async Task Should_ReturnPlaces_WhenAnyExist()
    {
        var places = new[] { new Place { Name = "A" }, new Place { Name = "B" } };
        _repository.Setup(x => x.GetAllAsync(CancellationToken.None)).ReturnsAsync(places);
        var result = await _service.GetAllAsync(CancellationToken.None);
        result.Select(x => x.Name).Should().ContainInOrder("A", "B");
    }

    [Test]
    public async Task Should_ReturnNotFound_WhenPlaceDoesNotExist()
    {
        var id = Guid.NewGuid();
        _repository.Setup(x => x.GetByIdAsync(id, CancellationToken.None)).ReturnsAsync((Place?)null);
        var result = await _service.GetByIdAsync(id, CancellationToken.None);
        result.Error.Should().Be(Error.NotFound);
    }

    [Test]
    public async Task Should_CreatePlace()
    {
        var result = await _service.CreateAsync(new CreatePlaceRequest { Name = "Office" }, CancellationToken.None);
        result.Name.Should().Be("Office");
        _repository.Verify(x => x.AddAsync(It.Is<Place>(p => p.Name == "Office"), CancellationToken.None), Times.Once);
    }

    [Test]
    public async Task Should_UpdatePlace_WhenFound()
    {
        var place = new Place { Name = "Old" };
        _repository.Setup(x => x.GetByIdAsync(place.Id, CancellationToken.None)).ReturnsAsync(place);
        var result =
            await _service.UpdateAsync(place.Id, new UpdatePlaceRequest { Name = "New" }, CancellationToken.None);
        result.Value!.Name.Should().Be("New");
        _repository.Verify(x => x.UpdateAsync(place, CancellationToken.None), Times.Once);
    }

    [Test]
    public async Task Should_DeletePlace_WhenFound()
    {
        var place = new Place { Name = "Office" };
        _repository.Setup(x => x.GetByIdAsync(place.Id, CancellationToken.None)).ReturnsAsync(place);
        var result = await _service.DeleteAsync(place.Id, CancellationToken.None);
        result.IsSuccess.Should().BeTrue();
        _repository.Verify(x => x.DeleteAsync(place, CancellationToken.None), Times.Once);
    }
}
