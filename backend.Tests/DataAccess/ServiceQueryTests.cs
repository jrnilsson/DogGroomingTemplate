using backend.Model;
using backend.Schema.Queries;
using backend.Services;
using HotChocolate;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace backend.Tests.DataAccess
{
  /// <summary>
  /// DATA ACCESS LAYER TESTS - Testing Query Logic and Database Operations
  ///
  /// These tests focus on the data access layer - how you query and retrieve data.
  /// They test your query classes, repository patterns, or DbContext usage.
  ///
  /// Key characteristics:
  /// - Test LINQ queries work correctly
  /// - Verify relationships (Include/ThenInclude) load properly
  /// - Test filtering, sorting, pagination logic
  /// - Use in-memory database to avoid real DB dependencies
  ///
  /// WHEN TO USE: Test complex queries, query logic, or repository methods.
  /// </summary>
  public class ServiceQueryTests
  {
    private StoreDbContext CreateInMemoryDbContext()
    {
      var options = new DbContextOptionsBuilder<StoreDbContext>()
          .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
          .Options;

      return new StoreDbContext(options);
    }

    /// <summary>
    /// DATA ACCESS TEST: Verify GetServices returns all services.
    ///
    /// Tests the basic query method from ServiceQuery class.
    /// This ensures the IQueryable is constructed correctly.
    /// </summary>
    [Fact]
    public void GetServices_ReturnsQueryableOfServices()
    {
      // ARRANGE
      using var dbContext = CreateInMemoryDbContext();
      var category = new ServiceCategory { Id = 1, Name = "Grooming" };

      dbContext.ServiceCategories.Add(category);
      dbContext.Services.AddRange(
          new Service { Id = 1, Name = "Service A", CategoryId = 1, Category = category, DurationInMinutes = 30, Price = 25m },
          new Service { Id = 2, Name = "Service B", CategoryId = 1, Category = category, DurationInMinutes = 45, Price = 35m }
      );
      dbContext.SaveChanges();

      var serviceQuery = new ServiceQuery();

      // ACT: Execute the query method
      var queryable = serviceQuery.GetServices(dbContext);
      var services = queryable.ToList(); // Execute the query

      // ASSERT
      Assert.NotNull(queryable);
      Assert.Equal(2, services.Count);
      Assert.Contains(services, s => s.Name == "Service A");
      Assert.Contains(services, s => s.Name == "Service B");
    }

    /// <summary>
    /// DATA ACCESS TEST: Verify services are retrieved with their category relationships.
    ///
    /// Tests that Include() properly loads navigation properties (foreign key relationships).
    /// This is critical for avoiding N+1 query problems.
    /// </summary>
    [Fact]
    public async Task GetServices_WithInclude_LoadsCategoryData()
    {
      // ARRANGE
      using var dbContext = CreateInMemoryDbContext();
      var category = new ServiceCategory { Id = 1, Name = "Training" };
      var service = new Service
      {
        Id = 1,
        Name = "Puppy Training",
        CategoryId = 1,
        Category = category,
        DurationInMinutes = 60,
        Price = 50m
      };

      dbContext.ServiceCategories.Add(category);
      dbContext.Services.Add(service);
      await dbContext.SaveChangesAsync();

      var serviceQuery = new ServiceQuery();

      // ACT: Query with Include to load the Category
      var services = await serviceQuery.GetServices(dbContext)
          .Include(s => s.Category)
          .ToListAsync();

      // ASSERT: Verify the relationship was loaded (not null)
      Assert.Single(services);
      Assert.NotNull(services[0].Category);
      Assert.Equal("Training", services[0].Category!.Name);
    }

    /// <summary>
    /// DATA ACCESS TEST: Verify GetServiceByIdAsync retrieves the correct service.
    ///
    /// Tests a specific query method that finds by ID.
    /// Also tests exception handling for not found cases.
    /// </summary>
    [Fact]
    public async Task GetServiceByIdAsync_WithValidId_ReturnsService()
    {
      // ARRANGE
      using var dbContext = CreateInMemoryDbContext();
      var category = new ServiceCategory { Id = 1, Name = "Grooming" };
      var service = new Service
      {
        Id = 42,
        Name = "Deluxe Grooming",
        CategoryId = 1,
        Category = category,
        DurationInMinutes = 90,
        Price = 75m
      };

      dbContext.ServiceCategories.Add(category);
      dbContext.Services.Add(service);
      await dbContext.SaveChangesAsync();

      var serviceQuery = new ServiceQuery();

      // ACT: Retrieve by ID
      var result = await serviceQuery.GetServiceByIdAsync(42, dbContext);

      // ASSERT: Verify correct service was returned
      Assert.NotNull(result);
      Assert.Equal(42, result.Id);
      Assert.Equal("Deluxe Grooming", result.Name);
      Assert.Equal(75m, result.Price);
    }

    /// <summary>
    /// DATA ACCESS TEST: Verify exception is thrown when service not found.
    ///
    /// Tests error handling in the data access layer.
    /// This ensures your code fails gracefully with meaningful errors.
    /// </summary>
    [Fact]
    public async Task GetServiceByIdAsync_WithInvalidId_ThrowsException()
    {
      // ARRANGE: Empty database
      using var dbContext = CreateInMemoryDbContext();
      var serviceQuery = new ServiceQuery();

      // ACT & ASSERT: Verify exception is thrown
      var exception = await Assert.ThrowsAsync<GraphQLException>(
          async () => await serviceQuery.GetServiceByIdAsync(999, dbContext)
      );

      Assert.Contains("not found", exception.Message.ToLower());
    }

    /// <summary>
    /// DATA ACCESS TEST: Verify filtering services by price range.
    ///
    /// Tests that LINQ Where clauses work correctly with the database.
    /// This is important for search/filter functionality.
    /// </summary>
    [Fact]
    public async Task GetServices_FilteredByPriceRange_ReturnsMatchingServices()
    {
      // ARRANGE: Create services with various prices
      using var dbContext = CreateInMemoryDbContext();
      var category = new ServiceCategory { Id = 1, Name = "All" };

      dbContext.ServiceCategories.Add(category);
      dbContext.Services.AddRange(
          new Service { Id = 1, Name = "Cheap", CategoryId = 1, Category = category, DurationInMinutes = 30, Price = 15m },
          new Service { Id = 2, Name = "Medium", CategoryId = 1, Category = category, DurationInMinutes = 45, Price = 40m },
          new Service { Id = 3, Name = "Expensive", CategoryId = 1, Category = category, DurationInMinutes = 60, Price = 80m }
      );
      await dbContext.SaveChangesAsync();

      var serviceQuery = new ServiceQuery();

      // ACT: Filter for services between $30 and $50
      var filteredServices = await serviceQuery.GetServices(dbContext)
          .Where(s => s.Price >= 30m && s.Price <= 50m)
          .ToListAsync();

      // ASSERT: Only "Medium" should match
      Assert.Single(filteredServices);
      Assert.Equal("Medium", filteredServices[0].Name);
      Assert.Equal(40m, filteredServices[0].Price);
    }

    /// <summary>
    /// DATA ACCESS TEST: Verify sorting services by multiple fields.
    ///
    /// Tests complex OrderBy/ThenBy LINQ queries.
    /// Ensures sorting logic works as expected in the database.
    /// </summary>
    [Fact]
    public async Task GetServices_OrderedByCategoryThenPrice_ReturnsCorrectOrder()
    {
      // ARRANGE: Create services in different categories with different prices
      using var dbContext = CreateInMemoryDbContext();

      var categoryA = new ServiceCategory { Id = 1, Name = "A-Grooming" };
      var categoryB = new ServiceCategory { Id = 2, Name = "B-Training" };

      dbContext.ServiceCategories.AddRange(categoryA, categoryB);
      dbContext.Services.AddRange(
          new Service { Id = 1, Name = "Expensive Grooming", CategoryId = 1, Category = categoryA, DurationInMinutes = 60, Price = 60m },
          new Service { Id = 2, Name = "Cheap Grooming", CategoryId = 1, Category = categoryA, DurationInMinutes = 30, Price = 20m },
          new Service { Id = 3, Name = "Expensive Training", CategoryId = 2, Category = categoryB, DurationInMinutes = 90, Price = 70m },
          new Service { Id = 4, Name = "Cheap Training", CategoryId = 2, Category = categoryB, DurationInMinutes = 45, Price = 30m }
      );
      await dbContext.SaveChangesAsync();

      var serviceQuery = new ServiceQuery();

      // ACT: Sort by category name, then by price
      var sortedServices = await serviceQuery.GetServices(dbContext)
          .Include(s => s.Category)
          .OrderBy(s => s.Category!.Name)
          .ThenBy(s => s.Price)
          .ToListAsync();

      // ASSERT: Verify correct order
      Assert.Equal(4, sortedServices.Count);

      // Grooming category (A) should come first, sorted by price
      Assert.Equal("Cheap Grooming", sortedServices[0].Name);
      Assert.Equal(20m, sortedServices[0].Price);
      Assert.Equal("Expensive Grooming", sortedServices[1].Name);
      Assert.Equal(60m, sortedServices[1].Price);

      // Training category (B) should come second, sorted by price
      Assert.Equal("Cheap Training", sortedServices[2].Name);
      Assert.Equal(30m, sortedServices[2].Price);
      Assert.Equal("Expensive Training", sortedServices[3].Name);
      Assert.Equal(70m, sortedServices[3].Price);
    }

    /// <summary>
    /// DATA ACCESS TEST: Verify pagination works correctly.
    ///
    /// Tests Skip() and Take() for implementing pagination.
    /// Critical for performance when dealing with large datasets.
    /// </summary>
    [Fact]
    public async Task GetServices_WithPagination_ReturnsCorrectPage()
    {
      // ARRANGE: Create 10 services
      using var dbContext = CreateInMemoryDbContext();
      var category = new ServiceCategory { Id = 1, Name = "All" };

      dbContext.ServiceCategories.Add(category);
      for (int i = 1; i <= 10; i++)
      {
        dbContext.Services.Add(new Service
        {
          Id = i,
          Name = $"Service {i}",
          CategoryId = 1,
          Category = category,
          DurationInMinutes = 30,
          Price = 25m
        });
      }
      await dbContext.SaveChangesAsync();

      var serviceQuery = new ServiceQuery();

      // ACT: Get page 2 (skip first 3, take next 3)
      int pageSize = 3;
      int pageNumber = 2; // Second page (0-indexed would be 1)

      var pagedServices = await serviceQuery.GetServices(dbContext)
          .OrderBy(s => s.Id)
          .Skip((pageNumber - 1) * pageSize)
          .Take(pageSize)
          .ToListAsync();

      // ASSERT: Should get services 4, 5, 6
      Assert.Equal(3, pagedServices.Count);
      Assert.Equal("Service 4", pagedServices[0].Name);
      Assert.Equal("Service 5", pagedServices[1].Name);
      Assert.Equal("Service 6", pagedServices[2].Name);
    }
  }
}
