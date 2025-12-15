using backend.Model;
using backend.Services;

namespace backend.Schema.Queries
{
    [ExtendObjectType(typeof(Query))]
    public class ProductCategoryQuery
    {
        public async Task<ProductCategory> GetProductCategoryByIdAsync(int id, [Service] StoreDbContext db)
        {
            var category = await db.ProductCategories.FindAsync(id);
            if (category == null)
            {
                throw new GraphQLException($"ProductCategory with id {id} not found.");
            }
            return category;
        }

        [UsePaging]
        [UseFiltering]
        [UseSorting]
        public IQueryable<ProductCategory> GetProductCategories([Service] StoreDbContext db) => db.ProductCategories;
    }
}
