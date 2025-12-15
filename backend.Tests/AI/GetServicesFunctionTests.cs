using backend.AI;
using backend.Model;
using backend.Schema.Queries;
using backend.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace backend.Tests.AI
{
  /// <summary>
  /// Unit tests for the GetServicesFunction class.
  ///
  /// ESSENTIAL UNIT TEST CONCEPTS:
  /// 1. **Isolation**: Tests should run independently without affecting each other
  /// 2. **Arrange-Act-Assert (AAA)**: Structure tests in three clear phases
  /// 3. **Descriptive Names**: Test names should describe what they test and expected outcome
  /// 4. **Test One Thing**: Each test should verify a single behavior
  /// 5. **Use Test Doubles**: Mock/fake dependencies to isolate the unit under test
  /// </summary>
  public class GetServicesFunctionTests
  {
    /// <summary>
    /// Helper method to create a fresh in-memory database for each test.
    /// This ensures test isolation - each test gets a clean database.
    /// </summary>
    private StoreDbContext CreateInMemoryDbContext()
    {
      var options = new DbContextOptionsBuilder<StoreDbContext>()
          .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()) // Unique DB per test
          .Options;

      return new StoreDbContext(options);
    }

    /// <summary>
    /// TEST 1: Verify that the function returns services with correct JSON structure and all fields.
    ///
    /// This test focuses on validating the JSON output format and ensuring all fields
    /// (id, name, category, duration, price) are properly serialized.
    /// We test with ONE service to keep the test focused on structure, not quantity.
    /// </summary>
    [Fact]
    public async Task ExecuteAsync_WithService_ReturnsCorrectJsonStructure()
    {
      // ARRANGE: Create a single service with all fields populated
      using var dbContext = CreateInMemoryDbContext();

      var category = new ServiceCategory { Id = 1, Name = "Grooming" };
      var service = new Service
      {
        Id = 42,
        Name = "Basic Wash",
        CategoryId = 1,
        Category = category,
        DurationInMinutes = 30,
        Price = 25.50m
      };

      dbContext.ServiceCategories.Add(category);
      dbContext.Services.Add(service);
      await dbContext.SaveChangesAsync();

      var serviceQuery = new ServiceQuery();
      var function = new GetServicesFunction(serviceQuery, dbContext);

      // ACT: Execute the method we're testing
      var result = await function.ExecuteAsync("test-user-id", new Dictionary<string, object>());

      // ASSERT: Verify the JSON structure contains all expected fields with correct values
      Assert.NotNull(result);
      Assert.NotEmpty(result);

      // Verify all fields are present in the JSON
      Assert.Contains("\"id\":42", result);  // Service ID
      Assert.Contains("Basic Wash", result);  // Service name
      Assert.Contains("Grooming", result);  // Category name
      Assert.Contains("\"duration\":30", result);  // Duration
      Assert.Contains("\"price\":25.5", result);  // Price (JSON serializes 25.50 as 25.5)
    }

    /// <summary>
    /// TEST 2: Verify behavior when database is empty.
    ///
    /// Edge cases are important! Testing with no data ensures the function
    /// handles empty results gracefully without crashing.
    /// </summary>
    [Fact]
    public async Task ExecuteAsync_WithNoServices_ReturnsEmptyArray()
    {
      // ARRANGE: Empty database
      using var dbContext = CreateInMemoryDbContext();
      var serviceQuery = new ServiceQuery();
      var function = new GetServicesFunction(serviceQuery, dbContext);

      // ACT
      var result = await function.ExecuteAsync("test-user-id", new Dictionary<string, object>());

      // ASSERT: Should return an empty JSON array
      Assert.NotNull(result);
      Assert.Equal("[]", result);
    }

    /// <summary>
    /// TEST 3: Verify that FunctionName property returns the correct identifier.
    ///
    /// Simple property tests are still valuable - they document expected values
    /// and catch accidental changes.
    /// </summary>
    [Fact]
    public void FunctionName_ReturnsCorrectValue()
    {
      // ARRANGE
      using var dbContext = CreateInMemoryDbContext();
      var serviceQuery = new ServiceQuery();
      var function = new GetServicesFunction(serviceQuery, dbContext);

      // ACT & ASSERT
      Assert.Equal("get_services", function.FunctionName);
    }

    /// <summary>
    /// TEST 4: Verify services from multiple categories are correctly included.
    ///
    /// This tests that the function handles services with different categories properly,
    /// ensuring the Category relationship and join works correctly.
    /// This is DIFFERENT from Test 1 because it tests relationships across categories.
    /// </summary>
    [Fact]
    public async Task ExecuteAsync_WithMultipleCategories_ReturnsServicesWithCorrectCategories()
    {
      // ARRANGE: Create services in TWO different categories
      using var dbContext = CreateInMemoryDbContext();

      var groomingCategory = new ServiceCategory { Id = 1, Name = "Grooming" };
      var trainingCategory = new ServiceCategory { Id = 2, Name = "Training" };

      dbContext.ServiceCategories.AddRange(groomingCategory, trainingCategory);
      dbContext.Services.AddRange(
          new Service { Id = 1, Name = "Dog Wash", CategoryId = 1, Category = groomingCategory, DurationInMinutes = 30, Price = 25m },
          new Service { Id = 2, Name = "Puppy Training", CategoryId = 2, Category = trainingCategory, DurationInMinutes = 60, Price = 50m }
      );
      await dbContext.SaveChangesAsync();

      var serviceQuery = new ServiceQuery();
      var function = new GetServicesFunction(serviceQuery, dbContext);

      // ACT
      var result = await function.ExecuteAsync("test-user-id", new Dictionary<string, object>());

      // ASSERT: Both services with their respective categories should be present
      Assert.Contains("Dog Wash", result);
      Assert.Contains("Grooming", result);
      Assert.Contains("Puppy Training", result);
      Assert.Contains("Training", result);
    }

    /// <summary>
    /// TEST 5 - EDGE CASE: Verify services with zero price are handled correctly.
    ///
    /// Edge cases help ensure robustness. Free services (price = 0) should not break the system.
    /// This is a common scenario for consultations or promotional services.
    /// </summary>
    [Fact]
    public async Task ExecuteAsync_WithZeroPrice_HandlesCorrectly()
    {
      // ARRANGE: Service with price = 0 (free service)
      using var dbContext = CreateInMemoryDbContext();

      var category = new ServiceCategory { Id = 1, Name = "Consultation" };
      var service = new Service
      {
        Id = 1,
        Name = "Free Initial Consultation",
        CategoryId = 1,
        Category = category,
        DurationInMinutes = 15,
        Price = 0m // Edge case: free service
      };

      dbContext.ServiceCategories.Add(category);
      dbContext.Services.Add(service);
      await dbContext.SaveChangesAsync();

      var serviceQuery = new ServiceQuery();
      var function = new GetServicesFunction(serviceQuery, dbContext);

      // ACT
      var result = await function.ExecuteAsync("test-user-id", new Dictionary<string, object>());

      // ASSERT: Should handle zero price without errors
      Assert.NotNull(result);
      Assert.Contains("\"price\":0", result);
      Assert.Contains("Free Initial Consultation", result);
      Assert.Contains("Consultation", result);
    }
  }
}
