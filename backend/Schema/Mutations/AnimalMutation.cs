using backend.Model;
using backend.Model.Input;
using backend.Schema.InputTypes;
using backend.Services;
using HotChocolate;
using HotChocolate.Types;

namespace backend.Schema.Mutations
{
    [ExtendObjectType(typeof(Mutation))]
    public class AnimalMutation
    {
        public async Task<Animal> AddAnimal(
            AnimalInput input,
            [Service] StoreDbContext dbContext)
        {
            var animal = new Animal
            {
                Name = input.Name
            };

            dbContext.Animals.Add(animal);
            await dbContext.SaveChangesAsync();
            return animal;
        }

        public async Task<Animal> UpdateAnimal(
            int id,
            AnimalInput input,
            [Service] StoreDbContext dbContext)
        {
            var animal = await FindAnimalOrThrowAsync(id, dbContext);

            animal.Name = input.Name;
            await dbContext.SaveChangesAsync();
            return animal;
        }

        public async Task<bool> DeleteAnimal(
            int id,
            [Service] StoreDbContext dbContext)
        {
            var animal = await FindAnimalOrThrowAsync(id, dbContext);

            dbContext.Animals.Remove(animal);
            await dbContext.SaveChangesAsync();
            return true;
        }

        // Private helper to reduce duplication
        private static async Task<Animal> FindAnimalOrThrowAsync(int id, StoreDbContext dbContext)
        {
            var animal = await dbContext.Animals.FindAsync(id);
            if (animal == null)
                throw new GraphQLException($"Animal with id {id} not found.");
            return animal;
        }
    }
}