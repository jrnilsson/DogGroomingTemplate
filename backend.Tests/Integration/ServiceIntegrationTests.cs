using backend.Model;
using backend.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace backend.Tests.Integration
{
  /// <summary>
  /// INTEGRATION TESTS - Testing Multiple Components Together
  ///
  /// Unlike unit tests (which test one component in isolation), integration tests
  /// verify that multiple components work together correctly.
  ///
  /// Key differences from unit tests:
  /// - Tests real workflows/scenarios
  /// - May use real database (or more realistic test doubles)
  /// - Tests interactions between components
  /// - Slower than unit tests but more realistic
  /// - Catches issues that unit tests might miss (e.g., SQL syntax errors, relationship issues)
  ///
  /// WHEN TO USE: Test critical business workflows where multiple parts interact.
  /// </summary>
  public class ServiceIntegrationTests
  {
    /// <summary>
    /// Helper to create an in-memory database.
    /// For true integration tests, you might use a real test database instead.
    /// </summary>
    private StoreDbContext CreateInMemoryDbContext()
    {
      var options = new DbContextOptionsBuilder<StoreDbContext>()
          .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
          .Options;

      return new StoreDbContext(options);
    }

    /// <summary>
    /// INTEGRATION TEST: Complete workflow for creating and retrieving a service.
    ///
    /// This tests:
    /// 1. Database context initialization
    /// 2. Category creation and save
    /// 3. Service creation with foreign key relationship
    /// 4. Database persistence
    /// 5. Querying with Include (JOIN)
    /// 6. Data retrieval and validation
    ///
    /// This is MORE than a unit test because it tests the entire EF Core workflow,
    /// including relationships, cascading, and query execution.
    /// </summary>
    [Fact]
    public async Task CreateServiceWithCategory_ThenRetrieve_ReturnsCompleteData()
    {
      // ARRANGE: Set up the complete scenario
      using var dbContext = CreateInMemoryDbContext();

      // Step 1: Create a category
      var category = new ServiceCategory
      {
        Id = 1,
        Name = "Grooming Services"
      };
      dbContext.ServiceCategories.Add(category);
      await dbContext.SaveChangesAsync();

      // Step 2: Create a service linked to that category
      var service = new Service
      {
        Id = 1,
        Name = "Premium Dog Grooming",
        CategoryId = category.Id,
        DurationInMinutes = 90,
        Price = 75.00m
      };
      dbContext.Services.Add(service);
      await dbContext.SaveChangesAsync();

      // ACT: Retrieve the service with its category (simulating a real query)
      var retrievedService = await dbContext.Services
          .Include(s => s.Category) // This is the relationship JOIN
          .FirstOrDefaultAsync(s => s.Id == 1);

      // ASSERT: Verify the entire workflow worked
      Assert.NotNull(retrievedService);
      Assert.Equal("Premium Dog Grooming", retrievedService.Name);
      Assert.Equal(90, retrievedService.DurationInMinutes);
      Assert.Equal(75.00m, retrievedService.Price);

      // Critical: Verify the relationship was loaded correctly
      Assert.NotNull(retrievedService.Category);
      Assert.Equal("Grooming Services", retrievedService.Category.Name);
      Assert.Equal(category.Id, retrievedService.CategoryId);
    }

    /// <summary>
    /// INTEGRATION TEST: Verify that deleting a category with services throws an exception.
    ///
    /// This tests database configuration and EF Core relationship behavior.
    /// In your current setup, categories cannot be deleted if they have services,
    /// because the foreign key is required and cascade delete is not configured.
    ///
    /// This is actually GOOD behavior - it prevents accidental data loss!
    /// </summary>
    [Fact]
    public async Task DeleteCategory_WithServices_ThrowsException()
    {
      // ARRANGE: Create category with multiple services
      using var dbContext = CreateInMemoryDbContext();

      var category = new ServiceCategory { Id = 1, Name = "Training" };
      var service1 = new Service { Id = 1, Name = "Basic Training", CategoryId = 1, Category = category, DurationInMinutes = 60, Price = 50m };
      var service2 = new Service { Id = 2, Name = "Advanced Training", CategoryId = 1, Category = category, DurationInMinutes = 90, Price = 75m };

      dbContext.ServiceCategories.Add(category);
      dbContext.Services.AddRange(service1, service2);
      await dbContext.SaveChangesAsync();

      // ACT & ASSERT: Deleting the category should throw an exception
      // because services still reference it
      await Assert.ThrowsAsync<InvalidOperationException>(async () =>
      {
        dbContext.ServiceCategories.Remove(category);
        await dbContext.SaveChangesAsync();
      });

      // Alternative: If you wanted to allow deletion, you'd first need to:
      // 1. Delete all services first, OR
      // 2. Configure cascade delete in your model
    }

    /// <summary>
    /// INTEGRATION TEST: Test querying with filtering and sorting.
    ///
    /// This verifies that complex LINQ queries work correctly with the database,
    /// including WHERE clauses, ORDER BY, and projections.
    /// </summary>
    [Fact]
    public async Task GetServices_FilteredByPrice_ReturnsCorrectResults()
    {
      // ARRANGE: Create services with various prices
      using var dbContext = CreateInMemoryDbContext();

      var category = new ServiceCategory { Id = 1, Name = "All Services" };
      dbContext.ServiceCategories.Add(category);
      dbContext.Services.AddRange(
          new Service { Id = 1, Name = "Budget Wash", CategoryId = 1, Category = category, DurationInMinutes = 30, Price = 20m },
          new Service { Id = 2, Name = "Standard Wash", CategoryId = 1, Category = category, DurationInMinutes = 45, Price = 35m },
          new Service { Id = 3, Name = "Luxury Wash", CategoryId = 1, Category = category, DurationInMinutes = 60, Price = 60m }
      );
      await dbContext.SaveChangesAsync();

      // ACT: Query for services under $40
      var affordableServices = await dbContext.Services
          .Where(s => s.Price < 40m)
          .OrderBy(s => s.Price)
          .ToListAsync();

      // ASSERT: Verify filtering and ordering worked correctly
      Assert.Equal(2, affordableServices.Count);
      Assert.Equal("Budget Wash", affordableServices[0].Name);
      Assert.Equal(20m, affordableServices[0].Price);
      Assert.Equal("Standard Wash", affordableServices[1].Name);
      Assert.Equal(35m, affordableServices[1].Price);
    }
  }
}
