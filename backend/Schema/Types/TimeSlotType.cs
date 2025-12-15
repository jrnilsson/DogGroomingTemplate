using backend.Model;
using backend.Schema.DataLoaders;
using backend.Services;
using Microsoft.EntityFrameworkCore;

namespace backend.Schema.Types
{
    [ExtendObjectType(typeof(TimeSlot))]
    public class TimeSlotType
    {
        public async Task<IEnumerable<Appointment>?> GetAppointmentsAsync(
            [Parent] TimeSlot timeslot,
            AppointmentsByTimeSlotIdDataLoader dataLoader,
            CancellationToken cancellationToken)
        {
            return await dataLoader.LoadAsync(timeslot.Id, cancellationToken);
        }
        [GraphQLIgnore]
        public ICollection<AppointmentTimeSlotLink> AppointmentTimeSlotLinks([Parent] TimeSlot timeslot) => timeslot.AppointmentTimeSlotLinks;
    }
}
