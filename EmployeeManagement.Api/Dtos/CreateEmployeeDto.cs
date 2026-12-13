using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Api.Dtos;

/// <summary>Payload for creating an employee.</summary>
public sealed record CreateEmployeeDto
{
    [Required]
    public required string Code { get; init; }

    [Required, MaxLength(100)]
    public required string Name { get; init; }

    [Range(typeof(decimal), "0.01", "79228162514264337593543950335")]
    public decimal Salary { get; init; }

    [Range(18, 65)]
    public int Age { get; init; }
}
