using backend.Model;
using backend.Model.Input;
using backend.Schema.InputTypes;
using backend.Services;
using HotChocolate;
using HotChocolate.Types;

namespace backend.Schema.Mutations
{
    [ExtendObjectType(typeof(Mutation))]
    public class PetMutation
    {
        public async Task<Pet> AddPet(
            PetInput input,
            [Service] StoreDbContext dbContext)
        {
            var pet = new Pet
            {
                Name = input.Name,
                BreedId = input.BreedId,
                OwnerId = input.OwnerId
            };

            dbContext.Pets.Add(pet);
            await dbContext.SaveChangesAsync();
            return pet;
        }

        public async Task<Pet> UpdatePet(
            int id,
            PetInput input,
            [Service] StoreDbContext dbContext)
        {
            var pet = await FindPetOrThrowAsync(id, dbContext);

            pet.Name = input.Name;
            pet.BreedId = input.BreedId;
            pet.OwnerId = input.OwnerId;

            await dbContext.SaveChangesAsync();
            return pet;
        }

        public async Task<bool> DeletePet(
            int id,
            [Service] StoreDbContext dbContext)
        {
            var pet = await FindPetOrThrowAsync(id, dbContext);

            dbContext.Pets.Remove(pet);
            await dbContext.SaveChangesAsync();
            return true;
        }

        private static async Task<Pet> FindPetOrThrowAsync(int id, StoreDbContext dbContext)
        {
            var pet = await dbContext.Pets.FindAsync(id);
            if (pet == null)
                throw new GraphQLException($"Pet with id {id} not found.");
            return pet;
        }
    }
}