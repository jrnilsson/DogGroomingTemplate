using backend.Model;
using backend.Schema.DataLoaders;

namespace backend.Schema.Types
{
    [ExtendObjectType(typeof(Client))]
    public class ClientType
    {
        public async Task<Person?> GetPersonAsync(
            [Parent] Client client,
            PersonByIdDataLoader dataLoader,
            CancellationToken cancellationToken)
        {
            return await dataLoader.LoadAsync(client.PersonId, cancellationToken);
        }
        [GraphQLIgnore]
        public int PersonId([Parent] Client client) => client.PersonId;
    }
}
