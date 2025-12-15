using backend.Model;
using backend.Model.Input;
using backend.Schema.InputTypes;
using backend.Services;
using HotChocolate;
using HotChocolate.Types;

namespace backend.Schema.Mutations
{
    [ExtendObjectType(typeof(Mutation))]
    public class ClientMutation
    {
        public async Task<Client> AddClient(
            ClientInput input,
            [Service] StoreDbContext dbContext)
        {
            var client = new Client
            {
                PersonId = input.PersonId
            };

            dbContext.Clients.Add(client);
            await dbContext.SaveChangesAsync();
            return client;
        }

        public async Task<Client> UpdateClient(
            int id,
            ClientInput input,
            [Service] StoreDbContext dbContext)
        {
            var client = await FindClientOrThrowAsync(id, dbContext);

            client.PersonId = input.PersonId;
            await dbContext.SaveChangesAsync();
            return client;
        }

        public async Task<bool> DeleteClient(
            int id,
            [Service] StoreDbContext dbContext)
        {
            var client = await FindClientOrThrowAsync(id, dbContext);

            dbContext.Clients.Remove(client);
            await dbContext.SaveChangesAsync();
            return true;
        }

        private static async Task<Client> FindClientOrThrowAsync(int id, StoreDbContext dbContext)
        {
            var client = await dbContext.Clients.FindAsync(id);
            if (client == null)
                throw new GraphQLException($"Client with id {id} not found.");
            return client;
        }
    }
}