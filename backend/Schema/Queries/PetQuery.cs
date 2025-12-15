using backend.Model;
using backend.Services;

namespace backend.Schema.Queries
{
    [ExtendObjectType(typeof(Query))]
    public class PetQuery
    {
        public async Task<Pet> GetPetByIdAsync(int id, [Service] StoreDbContext db)
        {
            var pet = await db.Pets.FindAsync(id);
            if (pet == null)
            {
                throw new GraphQLException($"Pet with id {id} not found.");
            }
            return pet;
        }

        [UsePaging]
        [UseFiltering]
        [UseSorting]
        public IQueryable<Pet> GetPets([Service] StoreDbContext db) => db.Pets;
    }
}