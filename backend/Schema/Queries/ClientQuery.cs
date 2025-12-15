using backend.Model;
using backend.Services;

namespace backend.Schema.Queries
{
    [ExtendObjectType(typeof(Query))]
    public class ClientQuery
    {
        public async Task<Client> GetClientByIdAsync(int id, [Service] StoreDbContext db)
        {
            var client = await db.Clients.FindAsync(id);
            if (client == null)
            {
                throw new GraphQLException($"Client with id {id} not found.");
            }
            return client;
        }

        [UsePaging]
        [UseFiltering]
        [UseSorting]
        public IQueryable<Client> GetClients([Service] StoreDbContext db) => db.Clients;
    }
}
