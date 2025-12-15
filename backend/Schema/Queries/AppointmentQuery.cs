using backend.Model;
using backend.Services;

namespace backend.Schema.Queries
{
    [ExtendObjectType(typeof(Query))]
    public class AppointmentQuery
    {
        public async Task<Appointment> GetAppointmentByIdAsync(int id, [Service] StoreDbContext db)
        {
            var appointment = await db.Appointments.FindAsync(id);
            if (appointment == null)
            {
                throw new GraphQLException($"Appointment with id {id} not found.");
            }
            return appointment;
        }

        [UsePaging]
        [UseFiltering]
        [UseSorting]
        public IQueryable<Appointment> GetAppointments([Service] StoreDbContext db) => db.Appointments;
    }
}