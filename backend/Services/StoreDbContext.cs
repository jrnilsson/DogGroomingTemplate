using Microsoft.EntityFrameworkCore;
using backend.Model;

namespace backend.Services
{
    public class StoreDbContext : DbContext
    {
        public StoreDbContext(DbContextOptions<StoreDbContext> options)
            : base(options) { }

        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<AppointmentProductLink> AppointmentProductLinks { get; set; }
        public DbSet<AppointmentServiceLink> AppointmentServiceLinks { get; set; }
        public DbSet<AppointmentTimeSlotLink> AppointmentTimeSlotLinks { get; set; }
        public DbSet<Owner> Owners { get; set; }
        public DbSet<Pet> Pets { get; set; }
        public DbSet<Client> Clients { get; set; }
        public DbSet<Person> People { get; set; }
        public DbSet<Animal> Animals { get; set; }
        public DbSet<Breed> Breeds { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductCategory> ProductCategories { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<ServiceCategory> ServiceCategories { get; set; }
        public DbSet<TimeSlot> TimeSlots { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // === Keys And Relationships ===

            // AppointmentProductLink: composite key and relationships
            modelBuilder.Entity<AppointmentProductLink>()
                .HasKey(ap => new { ap.AppointmentId, ap.ProductId });

            modelBuilder.Entity<AppointmentProductLink>()
                .HasOne(ap => ap.Appointment)
                .WithMany(a => a.AppointmentProductLinks)
                .HasForeignKey(ap => ap.AppointmentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<AppointmentProductLink>()
                .HasOne(ap => ap.Product)
                .WithMany(p => p.AppointmentProductLinks)
                .HasForeignKey(ap => ap.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // AppointmentServiceLink: composite key and relationships
            modelBuilder.Entity<AppointmentServiceLink>()
                .HasKey(asl => new { asl.AppointmentId, asl.ServiceId });

            modelBuilder.Entity<AppointmentServiceLink>()
                .HasOne(asl => asl.Appointment)
                .WithMany(a => a.AppointmentServiceLinks)
                .HasForeignKey(asl => asl.AppointmentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<AppointmentServiceLink>()
                .HasOne(asl => asl.Service)
                .WithMany(s => s.AppointmentServiceLinks)
                .HasForeignKey(asl => asl.ServiceId)
                .OnDelete(DeleteBehavior.Restrict);

            // AppointmentTimeSlotLink: composite key and relationships
            modelBuilder.Entity<AppointmentTimeSlotLink>()
                .HasKey(atl => new { atl.AppointmentId, atl.TimeSlotId });

            modelBuilder.Entity<AppointmentTimeSlotLink>()
                .HasOne(atl => atl.Appointment)
                .WithMany(a => a.AppointmentTimeSlotLinks)
                .HasForeignKey(atl => atl.AppointmentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<AppointmentTimeSlotLink>()
                .HasOne(atl => atl.TimeSlot)
                .WithMany(t => t.AppointmentTimeSlotLinks)
                .HasForeignKey(atl => atl.TimeSlotId)
                .OnDelete(DeleteBehavior.Restrict);

            // Pet: Breed and Owner relationships
            modelBuilder.Entity<Pet>()
                .HasOne(p => p.Breed)
                .WithMany()
                .HasForeignKey(p => p.BreedId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Pet>()
                .HasOne(p => p.Owner)
                .WithMany()
                .HasForeignKey(p => p.OwnerId)
                .OnDelete(DeleteBehavior.Restrict);

            // Breed: Animal relationship
            modelBuilder.Entity<Breed>()
                .HasOne(b => b.Animal)
                .WithMany()
                .HasForeignKey(b => b.AnimalId)
                .OnDelete(DeleteBehavior.Restrict);

            // Owner: Person relationship
            modelBuilder.Entity<Owner>()
                .HasOne(o => o.Person)
                .WithOne()
                .HasForeignKey<Owner>(o => o.PersonId)
                .OnDelete(DeleteBehavior.Restrict);

            // Client: Person relationship
            modelBuilder.Entity<Client>()
                .HasOne(o => o.Person)
                .WithOne()
                .HasForeignKey<Client>(o => o.PersonId)
                .OnDelete(DeleteBehavior.Restrict);

            // Appointment: Pet, Owner, Client, TimeSlot relationships
            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Pet)
                .WithMany()
                .HasForeignKey(a => a.PetId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Owner)
                .WithMany()
                .HasForeignKey(a => a.OwnerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Client)
                .WithMany()
                .HasForeignKey(a => a.ClientId)
                .OnDelete(DeleteBehavior.Restrict);

            // Product: ProductCategory relationship
            modelBuilder.Entity<Product>()
                .HasOne(p => p.Category)
                .WithMany()
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // Service: ServiceCategory relationship
            modelBuilder.Entity<Service>()
                .HasOne(s => s.Category)
                .WithMany()
                .HasForeignKey(s => s.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // === Property defaults ===

            // Animal
            modelBuilder.Entity<Animal>()
                .Property(a => a.Name)
                .HasDefaultValue("");

            // Appointment
            modelBuilder.Entity<Appointment>()
                .Property(a => a.Created)
                .HasDefaultValueSql("GETDATE()");
            modelBuilder.Entity<Appointment>()
                .Property(a => a.Notes)
                .HasDefaultValue("");
            modelBuilder.Entity<Appointment>()
                .Property(a => a.IsCancelled)
                .HasDefaultValue(false);

            // Product
            modelBuilder.Entity<Product>()
                .Property(p => p.Name)
                .HasDefaultValue("");
            modelBuilder.Entity<Product>()
                .Property(p => p.Description)
                .HasDefaultValue("");
            modelBuilder.Entity<Product>()
                .Property(p => p.Price)
                .HasDefaultValue(0m);

            // Service
            modelBuilder.Entity<Service>()
                .Property(s => s.Name)
                .HasDefaultValue("");
            modelBuilder.Entity<Service>()
                .Property(s => s.Price)
                .HasDefaultValue(0m);
            modelBuilder.Entity<Service>()
                .Property(s => s.DurationInMinutes)
                .HasDefaultValue(0);

            // Breed
            modelBuilder.Entity<Breed>()
                .Property(b => b.Name)
                .HasDefaultValue("");

            // ProductCategory
            modelBuilder.Entity<ProductCategory>()
                .Property(pc => pc.Name)
                .HasDefaultValue("");

            // ServiceCategory
            modelBuilder.Entity<ServiceCategory>()
                .Property(sc => sc.Name)
                .HasDefaultValue("");

            // Person
            modelBuilder.Entity<Person>()
                .Property(p => p.FirstName)
                .HasDefaultValue("");
            modelBuilder.Entity<Person>()
                .Property(p => p.LastName)
                .HasDefaultValue("");
        }
    }
}
