using backend.Model;
using backend.Services;


namespace backend.Schema.Queries
{
    [ExtendObjectType(typeof(Query))]
    public class OwnerQuery
    {
        public async Task<Owner> GetOwnerByIdAsync(int id, [Service] StoreDbContext db)
        {
            var owner = await db.Owners.FindAsync(id);
            if (owner == null)
            {
                throw new GraphQLException($"Owner with id {id} not found.");
            }
            return owner;
        }

        [UsePaging]
        [UseFiltering]
        [UseSorting]
        public IQueryable<Owner> GetOwners([Service] StoreDbContext db) => db.Owners;
    }
}