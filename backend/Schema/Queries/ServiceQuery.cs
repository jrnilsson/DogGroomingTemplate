using backend.Model;
using backend.Services;

namespace backend.Schema.Queries
{
    [ExtendObjectType(typeof(Query))]
    public class ServiceQuery
    {
        public async Task<Service> GetServiceByIdAsync(int id, [Service] StoreDbContext db)
        {
            var service = await db.Services.FindAsync(id);
            if (service == null)
            {
                throw new GraphQLException($"Service with id {id} not found.");
            }
            return service;
        }

        [UsePaging(MaxPageSize = 200)]
        [UseFiltering]
        [UseSorting]
        public IQueryable<Service> GetServices([Service] StoreDbContext db) => db.Services;
    }
}
