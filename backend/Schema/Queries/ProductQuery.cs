using backend.Model;
using backend.Services;

namespace backend.Schema.Queries
{
    [ExtendObjectType(typeof(Query))]
    public class ProductQuery
    {
        public async Task<Product> GetProductByIdAsync(int id, [Service] StoreDbContext db)
        {
            var product = await db.Products.FindAsync(id);
            if (product == null)
            {
                throw new GraphQLException($"Product with id {id} not found.");
            }
            return product;
        }

        [UsePaging(MaxPageSize = 200)]
        [UseFiltering]
        [UseSorting]
        public IQueryable<Product> GetProducts([Service] StoreDbContext db) => db.Products;
    }
}
