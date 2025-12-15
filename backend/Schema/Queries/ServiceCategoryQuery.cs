using backend.Model;
using backend.Services;

namespace backend.Schema.Queries
{
    [ExtendObjectType(typeof(Query))]
    public class ServiceCategoryQuery
    {
        public async Task<ServiceCategory> GetServiceCategoryByIdAsync(int id, [Service] StoreDbContext db)
        {
            var category = await db.ServiceCategories.FindAsync(id);
            if (category == null)
            {
                throw new GraphQLException($"ServiceCategory with id {id} not found.");
            }
            return category;
        }

        [UsePaging]
        [UseFiltering]
        [UseSorting]
        public IQueryable<ServiceCategory> GetServiceCategories([Service] StoreDbContext db) => db.ServiceCategories;
    }
}
