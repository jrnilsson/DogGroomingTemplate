using backend.Model;
using backend.Model.Input;
using backend.Schema.InputTypes;
using backend.Services;
using HotChocolate;
using HotChocolate.Types;

namespace backend.Schema.Mutations
{
    [ExtendObjectType(typeof(Mutation))]
    public class OwnerMutation
    {
        public async Task<Owner> AddOwner(
            OwnerInput input,
            [Service] StoreDbContext dbContext)
        {
            var owner = new Owner
            {
                PersonId = input.PersonId
            };

            dbContext.Owners.Add(owner);
            await dbContext.SaveChangesAsync();
            return owner;
        }

        public async Task<Owner> UpdateOwner(
            int id,
            OwnerInput input,
            [Service] StoreDbContext dbContext)
        {
            var owner = await FindOwnerOrThrowAsync(id, dbContext);

            owner.PersonId = input.PersonId;
            await dbContext.SaveChangesAsync();
            return owner;
        }

        public async Task<bool> DeleteOwner(
            int id,
            [Service] StoreDbContext dbContext)
        {
            var owner = await FindOwnerOrThrowAsync(id, dbContext);

            dbContext.Owners.Remove(owner);
            await dbContext.SaveChangesAsync();
            return true;
        }

        private static async Task<Owner> FindOwnerOrThrowAsync(int id, StoreDbContext dbContext)
        {
            var owner = await dbContext.Owners.FindAsync(id);
            if (owner == null)
                throw new GraphQLException($"Owner with id {id} not found.");
            return owner;
        }
    }
}