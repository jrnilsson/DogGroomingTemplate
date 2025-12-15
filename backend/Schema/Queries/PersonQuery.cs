using backend.Model;
using backend.Services;

namespace backend.Schema.Queries
{
    [ExtendObjectType(typeof(Query))]
    public class PersonQuery
    {
        public async Task<Person> GetPersonByIdAsync(int id, [Service] StoreDbContext db)
        {
            var person = await db.People.FindAsync(id);
            if (person == null)
            {
                throw new GraphQLException($"Person with id {id} not found.");
            }
            return person;
        }

        [UsePaging]
        [UseFiltering]
        [UseSorting]
        public IQueryable<Person> GetPeople([Service] StoreDbContext db) => db.People;
    }
}
