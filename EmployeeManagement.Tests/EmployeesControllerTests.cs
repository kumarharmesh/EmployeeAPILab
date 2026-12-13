using EmployeeManagement.Api.Controllers;
using EmployeeManagement.Api.Dtos;
using EmployeeManagement.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace EmployeeManagement.Tests;

public sealed class EmployeesControllerTests
{
    [Fact]
    public async Task GetAll_WhenEmployeesExist_ReturnsOk()
    {
        // 1. Arrange: Fake the service and return one employee.
        var fakeService = new Mock<IEmployeeService>();
        IReadOnlyList<EmployeeResponseDto> employees =
        [
            new EmployeeResponseDto(1, "EMP001", "Asha", 50000m, 30)
        ];
        fakeService.Setup(service => service.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(employees);
        var controller = new EmployeesController(fakeService.Object);

        // 2. Act: Call the GetAll action.
        var result = await controller.GetAll(CancellationToken.None);

        // 3. Assert: The action returns HTTP 200 with the employee list.
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Same(employees, okResult.Value);
    }

    [Fact]
    public async Task GetAll_WhenNoEmployeesExist_ReturnsEmptyOkList()
    {
        // 1. Arrange: Fake the service and return an empty employee list.
        var fakeService = new Mock<IEmployeeService>();
        IReadOnlyList<EmployeeResponseDto> employees = [];
        fakeService.Setup(service => service.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(employees);
        var controller = new EmployeesController(fakeService.Object);

        // 2. Act: Call the GetAll action.
        var result = await controller.GetAll(CancellationToken.None);

        // 3. Assert: The action returns HTTP 200 with an empty list.
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Empty(Assert.IsAssignableFrom<IReadOnlyList<EmployeeResponseDto>>(okResult.Value));
    }

    [Fact]
    public async Task GetByCode_WhenEmployeeExists_ReturnsOk()
    {
        // 1. Arrange: Fake the service and return the requested employee.
        var fakeService = new Mock<IEmployeeService>();
        var employee = new EmployeeResponseDto(1, "EMP001", "Asha", 50000m, 30);
        fakeService.Setup(service => service.GetByCodeAsync("EMP001", It.IsAny<CancellationToken>()))
            .ReturnsAsync(employee);
        var controller = new EmployeesController(fakeService.Object);

        // 2. Act: Call the GetByCode action.
        var result = await controller.GetByCode("EMP001", CancellationToken.None);

        // 3. Assert: The action returns HTTP 200 with the employee.
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Same(employee, okResult.Value);
    }

    [Fact]
    public async Task GetByCode_WhenEmployeeDoesNotExist_ReturnsNotFound()
    {
        // 1. Arrange: Fake the service and return no employee.
        var fakeService = new Mock<IEmployeeService>();
        fakeService.Setup(service => service.GetByCodeAsync("EMP999", It.IsAny<CancellationToken>()))
            .ReturnsAsync((EmployeeResponseDto?)null);
        var controller = new EmployeesController(fakeService.Object);

        // 2. Act: Call the GetByCode action.
        var result = await controller.GetByCode("EMP999", CancellationToken.None);

        // 3. Assert: The action returns HTTP 404.
        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task Create_WhenCodeIsUnique_ReturnsCreated()
    {
        // 1. Arrange: Fake the service and return a newly created employee.
        var fakeService = new Mock<IEmployeeService>();
        var dto = new CreateEmployeeDto
        {
            Code = "EMP001",
            Name = "Asha",
            Salary = 50000m,
            Age = 30
        };
        var employee = new EmployeeResponseDto(1, "EMP001", "Asha", 50000m, 30);
        fakeService.Setup(service => service.CreateAsync(dto, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new EmployeeCreateResult(employee, false));
        var controller = new EmployeesController(fakeService.Object);

        // 2. Act: Call the Create action.
        var result = await controller.Create(dto, CancellationToken.None);

        // 3. Assert: The action returns HTTP 201 with a Location route.
        var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(nameof(EmployeesController.GetByCode), createdResult.ActionName);
        Assert.Same(employee, createdResult.Value);
    }

    [Fact]
    public async Task Create_WhenCodeAlreadyExists_ReturnsConflict()
    {
        // 1. Arrange: Fake the service and report a duplicate code.
        var fakeService = new Mock<IEmployeeService>();
        var dto = new CreateEmployeeDto
        {
            Code = "EMP001",
            Name = "Asha",
            Salary = 50000m,
            Age = 30
        };
        fakeService.Setup(service => service.CreateAsync(dto, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new EmployeeCreateResult(null, true));
        var controller = new EmployeesController(fakeService.Object);

        // 2. Act: Call the Create action.
        var result = await controller.Create(dto, CancellationToken.None);

        // 3. Assert: The action returns HTTP 409.
        Assert.IsType<ConflictResult>(result.Result);
    }
}
