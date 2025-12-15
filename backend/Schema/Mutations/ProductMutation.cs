using backend.Model;
using backend.Model.Input;
using backend.Schema.InputTypes;
using backend.Services;
using HotChocolate;
using HotChocolate.Types;

namespace backend.Schema.Mutations
{
    [ExtendObjectType(typeof(Mutation))]
    public class ProductMutation
    {
        public async Task<Product> AddProduct(
            ProductInput input,
            [Service] StoreDbContext dbContext)
        {
            var product = new Product
            {
                Name = input.Name,
                Description = input.Description,
                CategoryId = input.CategoryId,
                Price = input.Price
            };

            dbContext.Products.Add(product);
            await dbContext.SaveChangesAsync();
            return product;
        }

        public async Task<Product> UpdateProduct(
            int id,
            ProductInput input,
            [Service] StoreDbContext dbContext)
        {
            var product = await FindProductOrThrowAsync(id, dbContext);

            product.Name = input.Name;
            product.Description = input.Description;
            product.CategoryId = input.CategoryId;
            product.Price = input.Price;

            await dbContext.SaveChangesAsync();
            return product;
        }

        public async Task<bool> DeleteProduct(
            int id,
            [Service] StoreDbContext dbContext)
        {
            var product = await FindProductOrThrowAsync(id, dbContext);

            dbContext.Products.Remove(product);
            await dbContext.SaveChangesAsync();
            return true;
        }

        private static async Task<Product> FindProductOrThrowAsync(int id, StoreDbContext dbContext)
        {
            var product = await dbContext.Products.FindAsync(id);
            if (product == null)
                throw new GraphQLException($"Product with id {id} not found.");
            return product;
        }
    }
}