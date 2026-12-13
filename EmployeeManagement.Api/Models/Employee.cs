namespace EmployeeManagement.Api.Models;

public sealed class Employee
{
    public int Id { get; set; }
    public required string Code { get; set; }
    public required string Name { get; set; }
    public decimal Salary { get; set; }
    public int Age { get; set; }
}
