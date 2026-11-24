using Application.Common.Results;
using Application.DTOs.Departments;
using Application.Features.Departments;
using Application.Interfaces.Repositories;
using Domain.Entities;
using FluentAssertions;
using Moq;

namespace Application.Tests;

[TestFixture]
public sealed class DepartmentServiceTests
{
    private Mock<IDepartmentRepository> _repository = null!;
    private DepartmentService _service = null!;

    [SetUp]
    public void SetUp()
    {
        _repository = new Mock<IDepartmentRepository>();
        _service = new DepartmentService(_repository.Object);
    }

    [Test]
    public async Task Should_CreateDepartment()
    {
        var result = await _service.CreateAsync(new CreateDepartmentRequest { Name = "IT" }, CancellationToken.None);
        result.Name.Should().Be("IT");
        _repository.Verify(x => x.AddAsync(It.Is<Department>(d => d.Name == "IT"), CancellationToken.None), Times.Once);
    }

    [Test]
    public async Task Should_ReturnNotFound_WhenDepartmentDoesNotExist()
    {
        var result = await _service.GetByIdAsync(10, CancellationToken.None);
        result.Error.Should().Be(Error.NotFound);
    }

    [Test]
    public async Task Should_UpdateDepartment_WhenFound()
    {
        var department = new Department { Name = "Old" };
        _repository.Setup(x => x.GetByIdAsync(department.Id, CancellationToken.None)).ReturnsAsync(department);
        var result = await _service.UpdateAsync(department.Id, new UpdateDepartmentRequest { Name = "New" },
            CancellationToken.None);
        result.Value!.Name.Should().Be("New");
        _repository.Verify(x => x.UpdateAsync(department, CancellationToken.None), Times.Once);
    }

    [Test]
    public async Task Should_DeleteDepartment_WhenFound()
    {
        var department = new Department { Name = "IT" };
        _repository.Setup(x => x.GetByIdAsync(department.Id, CancellationToken.None)).ReturnsAsync(department);
        var result = await _service.DeleteAsync(department.Id, CancellationToken.None);
        result.IsSuccess.Should().BeTrue();
        _repository.Verify(x => x.DeleteAsync(department, CancellationToken.None), Times.Once);
    }
}
