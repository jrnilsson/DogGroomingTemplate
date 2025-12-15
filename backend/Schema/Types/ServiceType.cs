using backend.Model;
using backend.Schema.DataLoaders;
using backend.Services;
using Microsoft.EntityFrameworkCore;

namespace backend.Schema.Types
{
    [ExtendObjectType(typeof(Service))]
    public class ServiceType
    {
        public async Task<IEnumerable<Appointment>?> GetAppointmentAsync(
            [Parent] Service service,
            AppointmentsByServiceIdDataLoader dataLoader,
            CancellationToken cancellationToken)
        {
            return await dataLoader.LoadAsync(service.Id, cancellationToken);
        }
        public async Task<ServiceCategory?> GetCategoryAsync(
            [Parent] Service service,
            ServiceCategoryByIdDataLoader dataLoader,
            CancellationToken cancellationToken)
        {
            return await dataLoader.LoadAsync(service.CategoryId, cancellationToken);
        }
        [GraphQLIgnore]
        public int CategoryId([Parent] Service service) => service.CategoryId;
        [GraphQLIgnore]
        public ICollection<AppointmentServiceLink> AppointmentServiceLinks([Parent] Service service) => service.AppointmentServiceLinks;
    }
}