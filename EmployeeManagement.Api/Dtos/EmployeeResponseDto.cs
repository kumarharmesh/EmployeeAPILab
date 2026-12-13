namespace EmployeeManagement.Api.Dtos;

/// <summary>Employee data returned by the API.</summary>
public sealed record EmployeeResponseDto(int Id, string Code, string Name, decimal Salary, int Age);
