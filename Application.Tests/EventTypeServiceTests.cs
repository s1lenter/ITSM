using Application.Common.Results;
using Application.DTOs.EventTypes;
using Application.Features.EventTypes;
using Application.Interfaces.Repositories;
using Domain.Entities;
using FluentAssertions;
using Moq;

namespace Application.Tests;

[TestFixture]
public sealed class EventTypeServiceTests
{
    private Mock<IEventTypeRepository> _repository = null!;
    private EventTypeService _service = null!;

    [SetUp]
    public void SetUp()
    {
        _repository = new Mock<IEventTypeRepository>();
        _service = new EventTypeService(_repository.Object);
    }

    [Test]
    public async Task Should_CreateEventType()
    {
        var result = await _service.CreateAsync(new CreateEventTypeRequest { Name = "Lifecycle change" },
            CancellationToken.None);
        result.Name.Should().Be("Lifecycle change");
        _repository.Verify(x => x.AddAsync(It.Is<EventType>(e => e.Name == "Lifecycle change"), CancellationToken.None),
            Times.Once);
    }

    [Test]
    public async Task Should_ReturnNotFound_WhenEventTypeDoesNotExist()
    {
        var result = await _service.GetByIdAsync(123, CancellationToken.None);
        result.Error.Should().Be(Error.NotFound);
    }

    [Test]
    public async Task Should_UpdateEventType_WhenFound()
    {
        var entity = new EventType { Name = "Old" };
        _repository.Setup(x => x.GetByIdAsync(entity.Id, CancellationToken.None)).ReturnsAsync(entity);
        var result = await _service.UpdateAsync(entity.Id, new UpdateEventTypeRequest { Name = "New" },
            CancellationToken.None);
        result.Value!.Name.Should().Be("New");
        _repository.Verify(x => x.UpdateAsync(entity, CancellationToken.None), Times.Once);
    }

    [Test]
    public async Task Should_DeleteEventType_WhenFound()
    {
        var entity = new EventType { Name = "Event" };
        _repository.Setup(x => x.GetByIdAsync(entity.Id, CancellationToken.None)).ReturnsAsync(entity);
        var result = await _service.DeleteAsync(entity.Id, CancellationToken.None);
        result.IsSuccess.Should().BeTrue();
        _repository.Verify(x => x.DeleteAsync(entity, CancellationToken.None), Times.Once);
    }
}
