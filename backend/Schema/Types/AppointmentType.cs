using backend.Model;
using backend.Schema.DataLoaders;

namespace backend.Schema.Types
{
    [ExtendObjectType(typeof(Appointment))]
    public class AppointmentType
    {
        public async Task<IEnumerable<Product>?> GetProductsAsync(
            [Parent] Appointment appointment,
            ProductsByAppointmentIdDataLoader dataLoader,
            CancellationToken cancellationToken)
        {
            return await dataLoader.LoadAsync(appointment.Id, cancellationToken);
        }
        [GraphQLIgnore]
        public ICollection<AppointmentProductLink> AppointmentProductLinks([Parent] Appointment appointment) => appointment.AppointmentProductLinks;
        public async Task<IEnumerable<Service>?> GetServicesAsync(
            [Parent] Appointment appointment,
            ServicesByAppointmentIdDataLoader dataLoader,
            CancellationToken cancellationToken)
        {
            return await dataLoader.LoadAsync(appointment.Id, cancellationToken);
        }
        [GraphQLIgnore]
        public ICollection<AppointmentServiceLink> AppointmentServiceLinks([Parent] Appointment appointment) => appointment.AppointmentServiceLinks;
        public async Task<IEnumerable<TimeSlot>?> GetTimeSlotsAsync(
            [Parent] Appointment appointment,
            TimeSlotsByAppointmentIdDataLoader dataLoader,
            CancellationToken cancellationToken)
        {
            return await dataLoader.LoadAsync(appointment.Id, cancellationToken);
        }
        [GraphQLIgnore]
        public ICollection<AppointmentTimeSlotLink> AppointmentTimeSlotLinks([Parent] Appointment appointment) => appointment.AppointmentTimeSlotLinks;
        public async Task<Client?> GetClientAsync(
            [Parent] Appointment appointment,
            ClientByIdDataLoader dataLoader,
            CancellationToken cancellationToken)
        {
            return await dataLoader.LoadAsync(appointment.ClientId, cancellationToken);
        }
        [GraphQLIgnore]
        public int ClientId([Parent] Appointment appointment) => appointment.ClientId;

        public async Task<Owner?> GetOwnerAsync(
            [Parent] Appointment appointment,
            OwnerByIdDataLoader dataLoader,
            CancellationToken cancellationToken)
        {
            return await dataLoader.LoadAsync(appointment.OwnerId, cancellationToken);
        }
        [GraphQLIgnore]
        public int OwnerId([Parent] Appointment appointment) => appointment.OwnerId;
        public async Task<Pet?> GetPetAsync(
            [Parent] Appointment appointment,
            PetByIdDataLoader dataLoader,
            CancellationToken cancellationToken)
        {
            return await dataLoader.LoadAsync(appointment.PetId, cancellationToken);
        }
        [GraphQLIgnore]
        public int PetId([Parent] Appointment appointment) => appointment.PetId;
    }
}
