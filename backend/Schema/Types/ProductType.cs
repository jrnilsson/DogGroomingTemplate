using backend.Model;
using backend.Schema.DataLoaders;
using backend.Services;

namespace backend.Schema.Types
{
    [ExtendObjectType(typeof(Product))]
    public class ProductType
    {
        public async Task<ProductCategory?> GetCategoryAsync(
            [Parent] Product product,
            ProductCategoryByIdDataLoader dataLoader,
            CancellationToken cancellationToken)
        {
            return await dataLoader.LoadAsync(product.CategoryId, cancellationToken);
        }

        public async Task<IEnumerable<Appointment>?> GetAppointmentAsync(
            [Parent] Product product,
            AppointmentsByProductIdDataLoader dataLoader,
            CancellationToken cancellationToken)
        {
            return await dataLoader.LoadAsync(product.Id, cancellationToken);
        }
        [GraphQLIgnore]
        public int CategoryId([Parent] Product product) => product.CategoryId;
        [GraphQLIgnore]
        public ICollection<AppointmentProductLink> AppointmentProductLinks([Parent] Product product) => product.AppointmentProductLinks;
    }
}
