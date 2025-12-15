using backend.Model;
using backend.Schema.DataLoaders;

namespace backend.Schema.Types
{
    [ExtendObjectType(typeof(Pet))]
    public class PetType
    {
        public async Task<Breed?> GetBreedAsync(
            [Parent] Pet pet,
            BreedByIdDataLoader dataLoader,
            CancellationToken cancellationToken)
        {
            return await dataLoader.LoadAsync(pet.BreedId, cancellationToken);
        }
        [GraphQLIgnore]
        public int BreedId([Parent] Pet pet) => pet.BreedId;
        public async Task<Owner?> GetOwnerAsync(
            [Parent] Pet pet,
            OwnerByIdDataLoader dataLoader,
            CancellationToken cancellationToken)
        {
            return await dataLoader.LoadAsync(pet.OwnerId, cancellationToken);
        }
        [GraphQLIgnore]
        public int OwnerId([Parent] Pet pet) => pet.OwnerId;
    }
}
