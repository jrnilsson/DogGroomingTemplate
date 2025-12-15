using backend.Model;
using backend.Schema.DataLoaders;

namespace backend.Schema.Types
{
    [ExtendObjectType(typeof(Breed))]
    public class BreedType
    {
        public async Task<Animal?> GetAnimalAsync(
            [Parent] Breed breed,
            AnimalByIdDataLoader dataLoader,
            CancellationToken cancellationToken)
        {
            return await dataLoader.LoadAsync(breed.AnimalId, cancellationToken);
        }
        [GraphQLIgnore]
        public int AnimalId([Parent] Breed breed) => breed.AnimalId;
    }
}
