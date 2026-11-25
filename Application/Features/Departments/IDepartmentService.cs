using Application.Common.Results;
using Application.DTOs.Departments;

namespace Application.Features.Departments;

public interface IDepartmentService
{
    Task<IReadOnlyList<DepartmentResponse>> GetAllAsync(CancellationToken cancellationToken);
    Task<Result<DepartmentResponse>> GetByIdAsync(long id, CancellationToken cancellationToken);
    Task<DepartmentResponse> CreateAsync(CreateDepartmentRequest request, CancellationToken cancellationToken);
    Task<Result<DepartmentResponse>> UpdateAsync(long id, UpdateDepartmentRequest request, CancellationToken cancellationToken);
    Task<Result> DeleteAsync(long id, CancellationToken cancellationToken);
}
