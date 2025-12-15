using backend.Model;
using backend.Model.Input;
using backend.Schema.InputTypes;
using backend.Services;
using HotChocolate;
using HotChocolate.Types;

namespace backend.Schema.Mutations
{
    [ExtendObjectType(typeof(Mutation))]
    public class ProductCategoryMutation
    {
        public async Task<ProductCategory> AddProductCategory(
            ProductCategoryInput input,
            [Service] StoreDbContext dbContext)
        {
            var category = new ProductCategory
            {
                Name = input.Name
            };

            dbContext.ProductCategories.Add(category);
            await dbContext.SaveChangesAsync();
            return category;
        }

        public async Task<ProductCategory> UpdateProductCategory(
            int id,
            ProductCategoryInput input,
            [Service] StoreDbContext dbContext)
        {
            var category = await FindProductCategoryOrThrowAsync(id, dbContext);

            category.Name = input.Name;

            await dbContext.SaveChangesAsync();
            return category;
        }

        public async Task<bool> DeleteProductCategory(
            int id,
            [Service] StoreDbContext dbContext)
        {
            var category = await FindProductCategoryOrThrowAsync(id, dbContext);

            dbContext.ProductCategories.Remove(category);
            await dbContext.SaveChangesAsync();
            return true;
        }

        private static async Task<ProductCategory> FindProductCategoryOrThrowAsync(int id, StoreDbContext dbContext)
        {
            var category = await dbContext.ProductCategories.FindAsync(id);
            if (category == null)
                throw new GraphQLException($"ProductCategory with id {id} not found.");
            return category;
        }
    }
}