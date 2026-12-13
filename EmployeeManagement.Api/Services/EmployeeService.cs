using EmployeeManagement.Api.Dtos;
using EmployeeManagement.Api.Models;
using EmployeeManagement.Api.Repositories;

namespace EmployeeManagement.Api.Services;

public sealed class EmployeeService(IEmployeeRepository repository) : IEmployeeService
{
    public async Task<IReadOnlyList<EmployeeResponseDto>> GetAllAsync(CancellationToken cancellationToken)
    {
        var employees = await repository.GetAllAsync(cancellationToken);
        return employees.Select(MapToResponse).ToList();
    }

    public async Task<EmployeeResponseDto?> GetByCodeAsync(string code, CancellationToken cancellationToken)
    {
        var employee = await repository.GetByCodeAsync(code, cancellationToken);
        return employee is null ? null : MapToResponse(employee);
    }

    public async Task<EmployeeCreateResult> CreateAsync(CreateEmployeeDto dto, CancellationToken cancellationToken)
    {
        if (await repository.CodeExistsAsync(dto.Code, cancellationToken))
        {
            return new EmployeeCreateResult(null, true);
        }

        var employee = new Employee
        {
            Code = dto.Code,
            Name = dto.Name,
            Salary = dto.Salary,
            Age = dto.Age
        };

        var created = await repository.AddAsync(employee, cancellationToken);
        return new EmployeeCreateResult(MapToResponse(created), false);
    }

    private static EmployeeResponseDto MapToResponse(Employee employee) =>
        new(employee.Id, employee.Code, employee.Name, employee.Salary, employee.Age);
}
