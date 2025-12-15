using backend.Model;
using backend.Model.Input;
using backend.Schema.InputTypes;
using backend.Services;
using HotChocolate;
using HotChocolate.Types;

namespace backend.Schema.Mutations
{
    [ExtendObjectType(typeof(Mutation))]
    public class BreedMutation
    {
        public async Task<Breed> AddBreed(
            BreedInput input,
            [Service] StoreDbContext dbContext)
        {
            var breed = new Breed
            {
                Name = input.Name,
                AnimalId = input.AnimalId
            };

            dbContext.Breeds.Add(breed);
            await dbContext.SaveChangesAsync();
            return breed;
        }

        public async Task<Breed> UpdateBreed(
            int id,
            BreedInput input,
            [Service] StoreDbContext dbContext)
        {
            var breed = await FindBreedOrThrowAsync(id, dbContext);

            breed.Name = input.Name;
            breed.AnimalId = input.AnimalId;

            await dbContext.SaveChangesAsync();
            return breed;
        }

        public async Task<bool> DeleteBreed(
            int id,
            [Service] StoreDbContext dbContext)
        {
            var breed = await FindBreedOrThrowAsync(id, dbContext);

            dbContext.Breeds.Remove(breed);
            await dbContext.SaveChangesAsync();
            return true;
        }

        // Private helper to reduce duplication
        private static async Task<Breed> FindBreedOrThrowAsync(int id, StoreDbContext dbContext)
        {
            var breed = await dbContext.Breeds.FindAsync(id);
            if (breed == null)
                throw new GraphQLException($"Breed with id {id} not found.");
            return breed;
        }
    }
}