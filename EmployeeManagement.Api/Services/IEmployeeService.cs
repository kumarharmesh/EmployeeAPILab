using EmployeeManagement.Api.Dtos;

namespace EmployeeManagement.Api.Services;

public interface IEmployeeService
{
    Task<IReadOnlyList<EmployeeResponseDto>> GetAllAsync(CancellationToken cancellationToken);
    Task<EmployeeResponseDto?> GetByCodeAsync(string code, CancellationToken cancellationToken);
    Task<EmployeeCreateResult> CreateAsync(CreateEmployeeDto dto, CancellationToken cancellationToken);
}
