using EmployeeManagement.Api.Dtos;

namespace EmployeeManagement.Api.Services;

public sealed record EmployeeCreateResult(EmployeeResponseDto? Employee, bool CodeAlreadyExists);
