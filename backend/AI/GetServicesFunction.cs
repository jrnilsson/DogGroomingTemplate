using System.Text.Json;
using backend.Services;
using backend.Schema.Queries;
using Microsoft.EntityFrameworkCore;

namespace backend.AI
{
    public class GetServicesFunction : IFunctionHandler
    {
        private readonly StoreDbContext _dbContext;
        private readonly ServiceQuery _serviceQuery;

        public string FunctionName => "get_services";

        public GetServicesFunction(ServiceQuery serviceQuery, StoreDbContext dbContext)
        {
            _dbContext = dbContext;
            _serviceQuery = serviceQuery;
        }

        public async Task<string> ExecuteAsync(string userId, Dictionary<string, object> args)
        {
            // Use the existing GraphQL resolver logic
            var servicesQuery = _serviceQuery.GetServices(_dbContext);
            
            var services = await servicesQuery
                .Include(s => s.Category)
                .ToListAsync();

            var result = services.Select(s => new
            {
                id = s.Id,
                name = s.Name,
                category = s.Category?.Name,
                duration = s.DurationInMinutes,
                price = s.Price
            });

            return JsonSerializer.Serialize(result);
        }
    }
}