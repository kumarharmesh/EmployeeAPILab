---
name: dotnet-unit-test
description: Writes simple .NET unit tests for beginners using xUnit and fake database calls (mocking) instead of connecting to a real SQL Server database.
---

# Simple .NET Unit Testing Rules (No Real Database)

The main application uses **SQL Server (`localhost\server25`)**, but **unit tests must NEVER connect to a real SQL Server database**. Instead, always fake (mock) the database calls so tests run fast and safely without needing a database connection.

## 1. Keep Tests Simple for Beginners
- Use **xUnit** (`[Fact]` for a single test, `[Theory]` for testing multiple inputs).
- Use **Moq** (or simple fake classes) to fake database/repository calls.
- Always organize tests into three clear sections with comments:
  - `// 1. Arrange` (create fake database responses and test data)
  - `// 2. Act` (call the service/controller method you are testing)
  - `// 3. Assert` (check if the method returned the right result)
- Write short comments explaining what the fake database is doing so junior developers understand it easily.
- Avoid complex C# features, reflection, or complicated setup helpers.

## 2. How to Fake Database Calls
- **Never** use `Server=localhost\server25` or a real `DbContext` inside unit tests.
- Always test business logic (Services/Controllers) by mocking the **Repository interface** (e.g., `IProductRepository`).
- Tell the fake repository what data to return using `.Setup(...).Returns(...)`.
- Verify that the service tried to save/delete data using `.Verify(...)` instead of checking a real SQL table.

## 3. Simple Example Template
Follow this clean, easy-to-read pattern when generating unit tests:

```csharp
using Moq;
using Xunit;

public class ProductServiceTests
{
    [Fact]
    public void GetProduct_WhenProductExists_ReturnsProduct()
    {
        // 1. Arrange: Create a fake database (repository) and tell it what to return
        var fakeRepo = new Mock<IProductRepository>();
        var sampleProduct = new Product { Id = 1, Name = "Laptop", Price = 50000 };

        // When GetById(1) is called, return our sampleProduct instead of hitting SQL Server
        fakeRepo.Setup(repo => repo.GetById(1)).Returns(sampleProduct);

        var service = new ProductService(fakeRepo.Object);

        // 2. Act: Call the service method we want to test
        var result = service.GetProduct(1);

        // 3. Assert: Check that we got the expected product back
        Assert.NotNull(result);
        Assert.Equal("Laptop", result.Name);
        Assert.Equal(50000, result.Price);
    }

    [Fact]
    public void AddProduct_WithValidProduct_CallsSaveInDatabase()
    {
        // 1. Arrange: Set up the fake repository
        var fakeRepo = new Mock<IProductRepository>();
        var service = new ProductService(fakeRepo.Object);
        var newProduct = new Product { Name = "Mouse", Price = 500 };

        // 2. Act: Call the method to add a product
        service.AddProduct(newProduct);

        // 3. Assert: Verify that the repository's Add method was called once (without touching SQL Server)
        fakeRepo.Verify(repo => repo.Add(newProduct), Times.Once);
    }
}
```
