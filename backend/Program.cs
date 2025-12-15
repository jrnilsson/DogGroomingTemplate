using backend.Configuration;
using backend.Schema.DataLoaders;
using backend.Schema.InputTypes;
using backend.Schema.Mutations;
using backend.Schema.Queries;
using backend.Schema.Types;
using backend.Services;
using backend.AI;
using Microsoft.EntityFrameworkCore;
using backend.Model.Configuration;

var builder = WebApplication.CreateBuilder(args);

// Bind CORS settings from configuration
var corsSettings = builder.Configuration.GetSection("Cors").Get<CorsSettings>() ?? new CorsSettings();

// Add CORS policy using configuration
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        // Use origins from configuration
        if (corsSettings.AllowedOrigins.Any())
        {
            policy.WithOrigins(corsSettings.AllowedOrigins);
        }
        else
        {
            // Fallback for development if no config is found
            policy.WithOrigins("http://localhost:5173", "https://localhost:5173");
        }

        policy.AllowAnyMethod()
              .AllowAnyHeader();

        // Allow credentials based on configuration
        if (corsSettings.AllowCredentials)
        {
            policy.AllowCredentials();
        }
    });
});


builder.Services.AddDbContextFactory<StoreDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services
    .AddGraphQLServer()
    .ModifyCostOptions(opt => { opt.MaxFieldCost = 10000; opt.MaxTypeCost = 10000; })
    .AddQueryType<Query>()
    .AddTypeExtension<AnimalQuery>()
    .AddTypeExtension<AppointmentQuery>()
    .AddTypeExtension<BreedQuery>()
    .AddTypeExtension<ClientQuery>()
    .AddTypeExtension<CompanyDetailsQuery>()
    .AddTypeExtension<OwnerQuery>()
    .AddTypeExtension<PersonQuery>()
    .AddTypeExtension<PetQuery>()
    .AddTypeExtension<ProductQuery>()
    .AddTypeExtension<ProductCategoryQuery>()
    .AddTypeExtension<ServiceQuery>()
    .AddTypeExtension<ServiceCategoryQuery>()
    .AddTypeExtension<TimeSlotQuery>()
    .AddMutationType<Mutation>()
    // Mutation extensions
    .AddTypeExtension<AiAgentMutations>()
    .AddTypeExtension<AnimalMutation>()
    .AddTypeExtension<AppointmentMutation>()
    .AddTypeExtension<BreedMutation>()
    .AddTypeExtension<ClientMutation>()
    .AddTypeExtension<OwnerMutation>()
    .AddTypeExtension<PersonMutation>()
    .AddTypeExtension<PetMutation>()
    .AddTypeExtension<ProductMutation>()
    .AddTypeExtension<ProductCategoryMutation>()
    .AddTypeExtension<ServiceMutation>()
    .AddTypeExtension<TimeSlotMutation>()
    // Object type extensions
    .AddTypeExtension<AnimalType>()
    .AddTypeExtension<AppointmentType>()
    .AddTypeExtension<BreedType>()
    .AddTypeExtension<ClientType>()
    .AddTypeExtension<CompanyDetailsType>()
    .AddTypeExtension<OwnerType>()
    .AddTypeExtension<PersonType>()
    .AddTypeExtension<PetType>()
    .AddTypeExtension<ProductCategoryType>()
    .AddTypeExtension<ProductType>()
    .AddTypeExtension<ServiceCategoryType>()
    .AddTypeExtension<ServiceType>()
    .AddTypeExtension<TimeSlotType>()
    // Input types
    .AddType<AnimalInputType>()
    .AddType<AppointmentInputType>()
    .AddType<BreedInputType>()
    .AddType<ClientInputType>()
    .AddType<OwnerInputType>()
    .AddType<PersonInputType>()
    .AddType<PetInputType>()
    .AddType<ProductInputType>()
    .AddType<ProductCategoryInputType>()
    .AddType<ServiceInputType>()
    .AddType<ServiceCategoryInputType>()
    .AddType<TimeSlotInputType>()
    .AddFiltering()
    .AddSorting()
    .AddProjections();

builder.Services.AddDataLoader<AnimalByIdDataLoader>();
builder.Services.AddDataLoader<AppointmentsByProductIdDataLoader>();
builder.Services.AddDataLoader<AppointmentsByServiceIdDataLoader>();
builder.Services.AddDataLoader<AppointmentsByTimeSlotIdDataLoader>();
builder.Services.AddDataLoader<BreedByIdDataLoader>();
builder.Services.AddDataLoader<ClientByIdDataLoader>();
builder.Services.AddDataLoader<OwnerByIdDataLoader>();
builder.Services.AddDataLoader<PersonByIdDataLoader>();
builder.Services.AddDataLoader<PetByIdDataLoader>();
builder.Services.AddDataLoader<ProductCategoryByIdDataLoader>();
builder.Services.AddDataLoader<ProductsByAppointmentIdDataLoader>();
builder.Services.AddDataLoader<ServiceCategoryByIdDataLoader>();
builder.Services.AddDataLoader<ServicesByAppointmentIdDataLoader>();
builder.Services.AddDataLoader<TimeSlotsByAppointmentIdDataLoader>();

// Register CompanySettings
builder.Services.Configure<CompanySettings>(
    builder.Configuration.GetSection("CompanySettings"));

// AI Services

builder.Services.Configure<GeminiSettings>(
    builder.Configuration.GetSection("Gemini"));

builder.Services.AddHttpClient<GeminiAiAgentService>();
builder.Services.AddTransient<IAiAgentService, GeminiAiAgentService>();
builder.Services.AddHttpContextAccessor();

// Register GraphQL Query classes for dependency injection
builder.Services.AddTransient<ServiceQuery>();

// Function Handlers
builder.Services.AddTransient<IFunctionHandler, GetServicesFunction>();

// Add memory cache for sessions
builder.Services.AddMemoryCache();
builder.Services.AddDistributedMemoryCache();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // Session expires after 30 min of inactivity
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

// Seed data in development environment
if (app.Environment.IsDevelopment())
{
    using (var scope = app.Services.CreateScope())
    {
        var services = scope.ServiceProvider;
        try
        {
            var context = services.GetRequiredService<StoreDbContext>();
            var seeder = new DataSeeder(context);
            await seeder.SeedAsync();
        }
        catch (Exception ex)
        {
            var logger = services.GetRequiredService<ILogger<Program>>();
            logger.LogError(ex, "An error occurred while seeding the database.");
        }
    }
}

app.UseHttpsRedirection();
app.UseCors("AllowFrontend");
app.UseSession();
app.UseRouting();
app.MapGraphQL();
app.Run();
