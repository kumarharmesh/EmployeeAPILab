using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Api.Dtos;

/// <summary>Payload for updating an employee.</summary>
public sealed record UpdateEmployeeDto
{
    [Required, MaxLength(100)]
    public required string Name { get; init; }

    [Range(typeof(decimal), "0.01", "79228162514264337593543950335")]
    public decimal Salary { get; init; }

    [Range(18, 65)]
    public int Age { get; init; }
}
