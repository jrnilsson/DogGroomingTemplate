using backend.Model;
using backend.Services;

namespace backend.Schema.Queries
{
    [ExtendObjectType(typeof(Query))]
    public class BreedQuery
    {
        public async Task<Breed> GetBreedByIdAsync(int id, [Service] StoreDbContext db)
        {
            var breed = await db.Breeds.FindAsync(id);
            if (breed == null)
            {
                throw new GraphQLException($"Breed with id {id} not found.");
            }
            return breed;
        }

        [UsePaging(MaxPageSize = 500)]
        [UseFiltering]
        [UseSorting]
        public IQueryable<Breed> GetBreeds([Service] StoreDbContext db) => db.Breeds;
    }
}
