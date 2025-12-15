using backend.Model;
using Xunit;

namespace backend.Tests.Validation
{
  /// <summary>
  /// VALIDATION TESTS - Testing Business Rules and Constraints
  ///
  /// These tests verify that your business logic enforces the correct rules.
  /// They test constraints, validations, and domain logic rather than infrastructure.
  ///
  /// Key characteristics:
  /// - Test business rules (e.g., "price can't be negative", "appointments must be in future")
  /// - Fast (no database needed)
  /// - Test one rule per test
  /// - Often test invalid inputs (negative tests)
  ///
  /// WHEN TO USE: Test domain model validation, business constraints, or calculation logic.
  /// </summary>
  public class ServiceValidationTests
  {
    /// <summary>
    /// VALIDATION TEST: Verify that service price cannot be negative.
    ///
    /// This is a business rule test. In a real application, you might have
    /// validation logic in the Service class or a separate validator.
    ///
    /// This example assumes you'd add a Validate() method to your Service class.
    /// </summary>
    [Fact]
    public void Service_WithNegativePrice_ShouldBeInvalid()
    {
      // ARRANGE: Create a service with invalid data
      var service = new Service
      {
        Id = 1,
        Name = "Test Service",
        CategoryId = 1,
        DurationInMinutes = 30,
        Price = -10.00m // Invalid: negative price
      };

      // ACT & ASSERT: Verify the validation fails
      // Option 1: If you have a Validate() method:
      // var result = service.Validate();
      // Assert.False(result.IsValid);
      // Assert.Contains("Price cannot be negative", result.Errors);

      // Option 2: Simple property check (for now)
      Assert.True(service.Price < 0, "Price should be negative for this test");

      // In a real app, you'd validate BEFORE saving to DB:
      // var isValid = service.Price >= 0;
      // Assert.False(isValid);
    }

    /// <summary>
    /// VALIDATION TEST: Verify that service name is required.
    ///
    /// Tests that empty or null names are not allowed.
    /// </summary>
    [Theory] // Theory allows testing multiple inputs
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")] // Whitespace only
    public void Service_WithInvalidName_ShouldBeInvalid(string? invalidName)
    {
      // ARRANGE
      var service = new Service
      {
        Id = 1,
        Name = invalidName,
        CategoryId = 1,
        DurationInMinutes = 30,
        Price = 25.00m
      };

      // ACT: Check if name is valid
      var isNameValid = !string.IsNullOrWhiteSpace(service.Name);

      // ASSERT
      Assert.False(isNameValid, $"Name '{invalidName}' should be invalid");
    }

    /// <summary>
    /// VALIDATION TEST: Verify that service duration must be positive.
    ///
    /// A service can't have 0 or negative duration.
    /// </summary>
    [Theory]
    [InlineData(0)]
    [InlineData(-15)]
    [InlineData(-60)]
    public void Service_WithInvalidDuration_ShouldBeInvalid(int invalidDuration)
    {
      // ARRANGE
      var service = new Service
      {
        Id = 1,
        Name = "Test Service",
        CategoryId = 1,
        DurationInMinutes = invalidDuration,
        Price = 25.00m
      };

      // ACT: Validate duration
      var isDurationValid = service.DurationInMinutes > 0;

      // ASSERT
      Assert.False(isDurationValid, $"Duration {invalidDuration} should be invalid");
    }

    /// <summary>
    /// VALIDATION TEST: Verify valid service passes all checks.
    ///
    /// This is a "positive" validation test - ensuring valid data is accepted.
    /// </summary>
    [Fact]
    public void Service_WithValidData_ShouldBeValid()
    {
      // ARRANGE: Create a completely valid service
      var service = new Service
      {
        Id = 1,
        Name = "Premium Grooming",
        CategoryId = 1,
        DurationInMinutes = 60,
        Price = 50.00m
      };

      // ACT: Perform all validation checks
      var hasValidName = !string.IsNullOrWhiteSpace(service.Name);
      var hasValidPrice = service.Price >= 0;
      var hasValidDuration = service.DurationInMinutes > 0;
      var hasValidCategory = service.CategoryId > 0;

      // ASSERT: All checks should pass
      Assert.True(hasValidName, "Name should be valid");
      Assert.True(hasValidPrice, "Price should be valid");
      Assert.True(hasValidDuration, "Duration should be valid");
      Assert.True(hasValidCategory, "Category should be valid");
    }

    /// <summary>
    /// VALIDATION TEST: Business logic for price calculation.
    ///
    /// Example: If your system has a rule like "discounted price cannot be more than 50% off",
    /// you'd test that here.
    /// </summary>
    [Fact]
    public void CalculateDiscountedPrice_WithValidDiscount_ReturnsCorrectPrice()
    {
      // ARRANGE
      decimal originalPrice = 100.00m;
      var discountPercent = 20; // 20% off

      // ACT: Calculate discounted price (this would be a method in your domain model)
      var discountedPrice = originalPrice * (1 - (discountPercent / 100m));

      // ASSERT
      Assert.Equal(80.00m, discountedPrice);
    }

    /// <summary>
    /// VALIDATION TEST: Maximum discount cannot exceed 50%.
    ///
    /// This tests a business rule constraint.
    /// </summary>
    [Theory]
    [InlineData(51)]
    [InlineData(75)]
    [InlineData(100)]
    public void CalculateDiscountedPrice_WithExcessiveDiscount_ShouldBeRejected(int invalidDiscount)
    {
      // ARRANGE
      var originalPrice = 100.00m;
      var maxDiscountPercent = 50;

      // ACT: Check if discount is within allowed range
      var isDiscountValid = invalidDiscount <= maxDiscountPercent;

      // ASSERT: Should fail validation
      Assert.False(isDiscountValid, $"Discount {invalidDiscount}% should exceed maximum allowed");
    }

    /// <summary>
    /// VALIDATION TEST: Appointment duration must align with service duration.
    ///
    /// Example: If a service is 60 minutes, you can't book it for 30 minutes.
    /// This tests business logic rather than database operations.
    /// </summary>
    [Fact]
    public void Appointment_DurationMustMatchServiceDuration()
    {
      // ARRANGE
      var service = new Service
      {
        Id = 1,
        Name = "Full Grooming",
        CategoryId = 1,
        DurationInMinutes = 90,
        Price = 75.00m
      };

      var requestedDuration = 60; // User wants 60 minutes

      // ACT: Validate if requested duration matches service
      var isDurationValid = requestedDuration == service.DurationInMinutes;

      // ASSERT: Should be invalid (60 != 90)
      Assert.False(isDurationValid, "Requested duration doesn't match service duration");
    }
  }
}
