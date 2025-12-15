# Backend Unit Tests

This directory contains unit tests for the backend application.

## Test Framework
- **xUnit**: The testing framework used for writing and running tests
- **EntityFrameworkCore.InMemory**: In-memory database for testing EF Core code

## Running Tests

```powershell
# Run all tests
dotnet test

# Run tests with detailed output
dotnet test --verbosity normal

# Run tests in a specific file
dotnet test --filter "FullyQualifiedName~GetServicesFunctionTests"

# Run a specific test
dotnet test --filter "FullyQualifiedName~GetServicesFunctionTests.ExecuteAsync_WithServices_ReturnsCorrectJsonStructure"
```

## Test Structure

Tests follow the **AAA (Arrange-Act-Assert)** pattern:
- **Arrange**: Set up test data and dependencies
- **Act**: Execute the method being tested
- **Assert**: Verify the results match expectations

## Essential Unit Testing Concepts

### 1. **Isolation**
Each test should run independently without affecting other tests. We achieve this by:
- Creating a unique in-memory database for each test
- Using `Guid.NewGuid().ToString()` as database name
- Disposing contexts with `using` statements

### 2. **Test One Thing**
Each test verifies a single behavior or scenario:
- ✅ `ExecuteAsync_WithServices_ReturnsCorrectJsonStructure` - Tests normal case
- ✅ `ExecuteAsync_WithNoServices_ReturnsEmptyArray` - Tests edge case (empty data)
- ✅ `FunctionName_ReturnsCorrectValue` - Tests property value
- ✅ `ExecuteAsync_WithMultipleServices_ReturnsAllServices` - Tests multiple records

### 3. **Descriptive Names**
Test names follow the pattern: `MethodName_Scenario_ExpectedBehavior`
- Makes it clear what's being tested
- Helps identify failures quickly
- Acts as documentation

### 4. **Use Test Doubles**
Instead of real databases, we use:
- **In-Memory Database**: Simulates EF Core database without SQL Server

### 5. **Test Edge Cases**
Beyond the "happy path", test:
- Empty data sets
- Null values
- Boundary conditions
- Error scenarios

## Best Practices Applied

1. **Helper Methods**: `CreateInMemoryDbContext()` reduces duplication
2. **Comments**: Explain the WHY, not the WHAT
3. **Meaningful Data**: Test data clearly shows what's being tested
4. **Complete Coverage**: Test normal cases, edge cases, and properties

## Adding More Tests

When adding new tests:
1. Identify the method/class to test
2. List all scenarios (happy path, edge cases, errors)
3. Write one test per scenario
4. Use descriptive names
5. Follow AAA pattern
6. Ensure isolation (no shared state between tests)
