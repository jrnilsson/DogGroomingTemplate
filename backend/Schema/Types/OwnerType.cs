using backend.Model;
using backend.Schema.DataLoaders;

namespace backend.Schema.Types
{
    [ExtendObjectType(typeof(Owner))]
    public class OwnerType
    {
        public async Task<Person?> GetPersonAsync(
            [Parent] Owner owner,
            PersonByIdDataLoader dataLoader,
            CancellationToken cancellationToken)
        {
            return await dataLoader.LoadAsync(owner.PersonId, cancellationToken);
        }
        [GraphQLIgnore]
        public int PersonId([Parent] Owner owner) => owner.PersonId;
    }
}
