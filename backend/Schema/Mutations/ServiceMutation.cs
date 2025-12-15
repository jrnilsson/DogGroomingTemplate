using backend.Model;
using backend.Model.Input;
using backend.Schema.InputTypes;
using backend.Services;
using HotChocolate;
using HotChocolate.Types;

namespace backend.Schema.Mutations
{
    [ExtendObjectType(typeof(Mutation))]
    public class ServiceMutation
    {
        public async Task<Service> AddService(
            ServiceInput input,
            [Service] StoreDbContext dbContext)
        {
            var service = new Service
            {
                Name = input.Name,
                CategoryId = input.CategoryId,
                DurationInMinutes = input.DurationInMinutes,
                Price = input.Price
            };

            dbContext.Services.Add(service);
            await dbContext.SaveChangesAsync();
            return service;
        }

        public async Task<Service> UpdateService(
            int id,
            ServiceInput input,
            [Service] StoreDbContext dbContext)
        {
            var service = await FindServiceOrThrowAsync(id, dbContext);

            service.Name = input.Name;
            service.CategoryId = input.CategoryId;
            service.DurationInMinutes = input.DurationInMinutes;
            service.Price = input.Price;

            await dbContext.SaveChangesAsync();
            return service;
        }

        public async Task<bool> DeleteService(
            int id,
            [Service] StoreDbContext dbContext)
        {
            var service = await FindServiceOrThrowAsync(id, dbContext);

            dbContext.Services.Remove(service);
            await dbContext.SaveChangesAsync();
            return true;
        }

        private static async Task<Service> FindServiceOrThrowAsync(int id, StoreDbContext dbContext)
        {
            var service = await dbContext.Services.FindAsync(id);
            if (service == null)
                throw new GraphQLException($"Service with id {id} not found.");
            return service;
        }
    }
}