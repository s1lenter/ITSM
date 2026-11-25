using Application.Common.Results;
using Application.DTOs.Departments;
using Application.Interfaces.Repositories;
using Domain.Entities;

namespace Application.Features.Departments;

public sealed class DepartmentService : IDepartmentService
{
    private readonly IDepartmentRepository _repository;

    public DepartmentService(IDepartmentRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<DepartmentResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        var departments = await _repository.GetAllAsync(cancellationToken);
        return departments.Select(Map).ToArray();
    }

    public async Task<Result<DepartmentResponse>> GetByIdAsync(long id, CancellationToken cancellationToken)
    {
        var department = await _repository.GetByIdAsync(id, cancellationToken);
        if (department is null)
        {
            return Result<DepartmentResponse>.Failure(Error.NotFound);
        }

        return Result<DepartmentResponse>.Success(Map(department));
    }

    public async Task<DepartmentResponse> CreateAsync(CreateDepartmentRequest request, CancellationToken cancellationToken)
    {
        var department = new Department { Name = request.Name };
        await _repository.AddAsync(department, cancellationToken);
        return Map(department);
    }

    public async Task<Result<DepartmentResponse>> UpdateAsync(long id, UpdateDepartmentRequest request, CancellationToken cancellationToken)
    {
        var department = await _repository.GetByIdAsync(id, cancellationToken);
        if (department is null)
        {
            return Result<DepartmentResponse>.Failure(Error.NotFound);
        }

        department.Name = request.Name;
        await _repository.UpdateAsync(department, cancellationToken);
        return Result<DepartmentResponse>.Success(Map(department));
    }

    public async Task<Result> DeleteAsync(long id, CancellationToken cancellationToken)
    {
        var department = await _repository.GetByIdAsync(id, cancellationToken);
        if (department is null)
        {
            return Result.Failure(Error.NotFound);
        }

        await _repository.DeleteAsync(department, cancellationToken);
        return Result.Success();
    }

    private static DepartmentResponse Map(Department department)
    {
        return new DepartmentResponse { Id = department.Id, Name = department.Name };
    }
}
