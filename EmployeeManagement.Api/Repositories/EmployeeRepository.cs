using EmployeeManagement.Api.Data;
using EmployeeManagement.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Api.Repositories;

public sealed class EmployeeRepository(EmployeeDbContext dbContext) : IEmployeeRepository
{
    public async Task<IReadOnlyList<Employee>> GetAllAsync(CancellationToken cancellationToken) =>
        await dbContext.Employees.AsNoTracking().OrderBy(employee => employee.Id).ToListAsync(cancellationToken);

    public async Task<Employee?> GetByCodeAsync(string code, CancellationToken cancellationToken) =>
        await dbContext.Employees.AsNoTracking().SingleOrDefaultAsync(
            employee => employee.Code == code, cancellationToken);

    public async Task<Employee?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        await dbContext.Employees.AsNoTracking().SingleOrDefaultAsync(
            employee => employee.Id == id, cancellationToken);

    public async Task<bool> CodeExistsAsync(string code, CancellationToken cancellationToken) =>
        await dbContext.Employees.AsNoTracking().AnyAsync(
            employee => employee.Code == code, cancellationToken);

    public async Task<Employee> AddAsync(Employee employee, CancellationToken cancellationToken)
    {
        dbContext.Employees.Add(employee);
        await dbContext.SaveChangesAsync(cancellationToken);
        return employee;
    }
}
