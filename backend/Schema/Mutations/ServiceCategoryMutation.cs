using backend.Model;
using backend.Model.Input;
using backend.Schema.InputTypes;
using backend.Services;
using HotChocolate;
using HotChocolate.Types;

namespace backend.Schema.Mutations
{
    [ExtendObjectType(typeof(Mutation))]
    public class ServiceCategoryMutation
    {
        public async Task<ServiceCategory> AddServiceCategory(
            ServiceCategoryInput input,
            [Service] StoreDbContext dbContext)
        {
            var category = new ServiceCategory
            {
                Name = input.Name
            };

            dbContext.ServiceCategories.Add(category);
            await dbContext.SaveChangesAsync();
            return category;
        }

        public async Task<ServiceCategory> UpdateServiceCategory(
            int id,
            ServiceCategoryInput input,
            [Service] StoreDbContext dbContext)
        {
            var category = await FindServiceCategoryOrThrowAsync(id, dbContext);

            category.Name = input.Name;

            await dbContext.SaveChangesAsync();
            return category;
        }

        public async Task<bool> DeleteServiceCategory(
            int id,
            [Service] StoreDbContext dbContext)
        {
            var category = await FindServiceCategoryOrThrowAsync(id, dbContext);

            dbContext.ServiceCategories.Remove(category);
            await dbContext.SaveChangesAsync();
            return true;
        }

        private static async Task<ServiceCategory> FindServiceCategoryOrThrowAsync(int id, StoreDbContext dbContext)
        {
            var category = await dbContext.ServiceCategories.FindAsync(id);
            if (category == null)
                throw new GraphQLException($"ServiceCategory with id {id} not found.");
            return category;
        }
    }
}