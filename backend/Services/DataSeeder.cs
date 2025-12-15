using backend.Model;
using backend.Model.Configuration;
using Microsoft.EntityFrameworkCore;

namespace backend.Services
{
  public class DataSeeder
  {
    private readonly StoreDbContext _context;

    public DataSeeder(StoreDbContext context)
    {
      _context = context;
    }

    public async Task SeedAsync()
    {
      // Ensure database is created and migrations are applied
      await _context.Database.MigrateAsync();

      // Only seed if database is empty
      if (await _context.ServiceCategories.AnyAsync())
      {
        return; // Database already seeded
      }

      await SeedServiceCategoriesAndServices();
      await SeedProductCategoriesAndProducts();
      await SeedAnimalsAndBreeds();
      await SeedTimeSlots();

      await _context.SaveChangesAsync();
    }

    private async Task SeedServiceCategoriesAndServices()
    {
      var grooming = new ServiceCategory { Name = "Grooming" };
      var healthcare = new ServiceCategory { Name = "Healthcare" };
      var training = new ServiceCategory { Name = "Training" };

      await _context.ServiceCategories.AddRangeAsync(grooming, healthcare, training);
      await _context.SaveChangesAsync();

      var services = new List<Service>
            {
                // Grooming Services
                new Service { Name = "Basic Wash", CategoryId = grooming.Id, DurationInMinutes = 30, Price = 35.00m },
                new Service { Name = "Full Grooming", CategoryId = grooming.Id, DurationInMinutes = 90, Price = 75.00m },
                new Service { Name = "Nail Trimming", CategoryId = grooming.Id, DurationInMinutes = 15, Price = 15.00m },
                new Service { Name = "Teeth Cleaning", CategoryId = grooming.Id, DurationInMinutes = 30, Price = 45.00m },
                new Service { Name = "Ear Cleaning", CategoryId = grooming.Id, DurationInMinutes = 15, Price = 20.00m },
                new Service { Name = "Haircut & Styling", CategoryId = grooming.Id, DurationInMinutes = 60, Price = 60.00m },

                // Healthcare Services
                new Service { Name = "Health Check", CategoryId = healthcare.Id, DurationInMinutes = 30, Price = 50.00m },
                new Service { Name = "Vaccination", CategoryId = healthcare.Id, DurationInMinutes = 20, Price = 40.00m },
                new Service { Name = "Flea Treatment", CategoryId = healthcare.Id, DurationInMinutes = 20, Price = 30.00m },

                // Training Services
                new Service { Name = "Basic Obedience", CategoryId = training.Id, DurationInMinutes = 60, Price = 65.00m },
                new Service { Name = "Puppy Training", CategoryId = training.Id, DurationInMinutes = 45, Price = 55.00m },
                new Service { Name = "Behavioral Consultation", CategoryId = training.Id, DurationInMinutes = 90, Price = 100.00m }
            };

      await _context.Services.AddRangeAsync(services);
    }

    private async Task SeedProductCategoriesAndProducts()
    {
      var foodCategory = new ProductCategory { Name = "Food & Treats" };
      var toysCategory = new ProductCategory { Name = "Toys" };
      var accessoriesCategory = new ProductCategory { Name = "Accessories" };
      var healthCategory = new ProductCategory { Name = "Health & Wellness" };

      await _context.ProductCategories.AddRangeAsync(foodCategory, toysCategory, accessoriesCategory, healthCategory);
      await _context.SaveChangesAsync();

      var products = new List<Product>
            {
                // Food & Treats
                new Product { Name = "Premium Dog Food (5kg)", Description = "High-quality dry dog food", CategoryId = foodCategory.Id, Price = 45.00m },
                new Product { Name = "Puppy Food (2kg)", Description = "Specially formulated for puppies", CategoryId = foodCategory.Id, Price = 28.00m },
                new Product { Name = "Dog Treats Mix", Description = "Assorted healthy treats", CategoryId = foodCategory.Id, Price = 12.00m },
                new Product { Name = "Dental Chews", Description = "For dental health", CategoryId = foodCategory.Id, Price = 15.00m },

                // Toys
                new Product { Name = "Chew Toy", Description = "Durable rubber chew toy", CategoryId = toysCategory.Id, Price = 8.00m },
                new Product { Name = "Rope Toy", Description = "Tug-of-war rope", CategoryId = toysCategory.Id, Price = 10.00m },
                new Product { Name = "Interactive Puzzle", Description = "Mental stimulation toy", CategoryId = toysCategory.Id, Price = 25.00m },
                new Product { Name = "Squeaky Toy Set", Description = "Set of 3 squeaky toys", CategoryId = toysCategory.Id, Price = 18.00m },

                // Accessories
                new Product { Name = "Leather Collar", Description = "Adjustable leather collar", CategoryId = accessoriesCategory.Id, Price = 22.00m },
                new Product { Name = "Retractable Leash", Description = "5m retractable leash", CategoryId = accessoriesCategory.Id, Price = 30.00m },
                new Product { Name = "Dog Bed (Medium)", Description = "Comfortable orthopedic bed", CategoryId = accessoriesCategory.Id, Price = 65.00m },
                new Product { Name = "Food Bowl Set", Description = "Stainless steel bowls", CategoryId = accessoriesCategory.Id, Price = 20.00m },

                // Health & Wellness
                new Product { Name = "Flea & Tick Collar", Description = "6-month protection", CategoryId = healthCategory.Id, Price = 35.00m },
                new Product { Name = "Vitamin Supplements", Description = "Daily multivitamin", CategoryId = healthCategory.Id, Price = 28.00m },
                new Product { Name = "Dog Shampoo", Description = "Hypoallergenic shampoo", CategoryId = healthCategory.Id, Price = 18.00m },
                new Product { Name = "Paw Balm", Description = "Protective paw cream", CategoryId = healthCategory.Id, Price = 12.00m }
            };

      await _context.Products.AddRangeAsync(products);
    }

    private async Task SeedAnimalsAndBreeds()
    {
      var dog = new Animal { Name = "Dog" };
      var cat = new Animal { Name = "Cat" };

      await _context.Animals.AddRangeAsync(dog, cat);
      await _context.SaveChangesAsync();

      var breeds = new List<Breed>
            {
                // Dog Breeds
                new Breed { Name = "Golden Retriever", AnimalId = dog.Id },
                new Breed { Name = "Labrador Retriever", AnimalId = dog.Id },
                new Breed { Name = "German Shepherd", AnimalId = dog.Id },
                new Breed { Name = "Bulldog", AnimalId = dog.Id },
                new Breed { Name = "Beagle", AnimalId = dog.Id },
                new Breed { Name = "Poodle", AnimalId = dog.Id },
                new Breed { Name = "Dachshund", AnimalId = dog.Id },
                new Breed { Name = "Yorkshire Terrier", AnimalId = dog.Id },
                new Breed { Name = "Chihuahua", AnimalId = dog.Id },
                new Breed { Name = "Mixed Breed", AnimalId = dog.Id },

                // Cat Breeds
                new Breed { Name = "Persian", AnimalId = cat.Id },
                new Breed { Name = "Maine Coon", AnimalId = cat.Id },
                new Breed { Name = "Siamese", AnimalId = cat.Id },
                new Breed { Name = "British Shorthair", AnimalId = cat.Id },
                new Breed { Name = "Domestic Shorthair", AnimalId = cat.Id }
            };

      await _context.Breeds.AddRangeAsync(breeds);
    }

    private async Task SeedTimeSlots()
    {
      var timeSlots = new List<TimeSlot>();

      // Create time slots for typical business hours (9 AM - 5 PM)
      var startHour = 9;
      var endHour = 17;
      var slotDurationMinutes = 30;

      // Create slots for the next 30 days (excluding Sundays)
      var today = DateOnly.FromDateTime(DateTime.Now);
      var daysToGenerate = 30;

      for (int day = 0; day < daysToGenerate; day++)
      {
        var currentDate = today.AddDays(day);

        // Skip Sundays (assuming salon is closed on Sundays)
        if (currentDate.DayOfWeek == DayOfWeek.Sunday)
        {
          continue;
        }

        // Create time slots for each day
        for (int hour = startHour; hour < endHour; hour++)
        {
          for (int minute = 0; minute < 60; minute += slotDurationMinutes)
          {
            var startTime = new TimeOnly(hour, minute);
            var endTime = startTime.AddMinutes(slotDurationMinutes);

            timeSlots.Add(new TimeSlot
            {
              Date = currentDate,
              StartTime = startTime,
              EndTime = endTime,
              IsEnabled = true
            });
          }
        }
      }

      await _context.TimeSlots.AddRangeAsync(timeSlots);
    }
  }
}
