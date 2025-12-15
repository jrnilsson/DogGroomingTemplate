using backend.Model;
using backend.Services;

namespace backend.Schema.Queries
{
    [ExtendObjectType(typeof(Query))]
    public class AnimalQuery
    {
        public async Task<Animal?> GetAnimalByIdAsync(int id,[Service] StoreDbContext db)
        {
            var animal = await db.Animals.FindAsync(id);
            if (animal == null)
            {
                throw new GraphQLException($"Animal with id {id} not found.");
            }
            return animal;
        }

        [UsePaging]
        [UseFiltering]
        [UseSorting]
        public IQueryable<Animal> GetAnimals([Service] StoreDbContext db) => db.Animals;
    }
}
