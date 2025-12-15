using backend.Model;
using backend.Model.Input;
using backend.Services;

namespace backend.Schema.Mutations
{
    [ExtendObjectType(typeof(Mutation))]
    public class AppointmentMutation
    {
        public async Task<Appointment> AddAppointment(
            AppointmentInput input,
            [Service] StoreDbContext dbContext)
        {
            var appointment = new Appointment
            {
                PetId = input.PetId,
                OwnerId = input.OwnerId,
                ClientId = input.ClientId,
                Notes = input.Notes,
                IsCancelled = input.IsCancelled
            };

            dbContext.Appointments.Add(appointment);
            await dbContext.SaveChangesAsync();

            if (input.ProductIds != null)
            {
                foreach (var productId in input.ProductIds)
                {
                    dbContext.AppointmentProductLinks.Add(new AppointmentProductLink
                    {
                        AppointmentId = appointment.Id,
                        ProductId = productId
                    });
                }
            }

            if (input.ServiceIds != null)
            {
                foreach (var serviceId in input.ServiceIds)
                {
                    dbContext.AppointmentServiceLinks.Add(new AppointmentServiceLink
                    {
                        AppointmentId = appointment.Id,
                        ServiceId = serviceId
                    });
                }
            }

            if (input.TimeSlotIds != null)
            {
                foreach (var timeslotId in input.TimeSlotIds)
                {
                    dbContext.AppointmentTimeSlotLinks.Add(new AppointmentTimeSlotLink
                    {
                        AppointmentId = appointment.Id,
                        TimeSlotId = timeslotId
                    });
                }
            }

            await dbContext.SaveChangesAsync();
            return appointment;
        }

        public async Task<Appointment> UpdateAppointment(
            int id,
            AppointmentInput input,
            [Service] StoreDbContext dbContext)
        {
            var appointment = await FindAppointmentOrThrowAsync(id, dbContext);

            appointment.PetId = input.PetId;
            appointment.OwnerId = input.OwnerId;
            appointment.ClientId = input.ClientId;
            appointment.Notes = input.Notes;
            appointment.IsCancelled = input.IsCancelled;

            // Remove existing links
            dbContext.AppointmentProductLinks.RemoveRange(
                dbContext.AppointmentProductLinks.Where(l => l.AppointmentId == appointment.Id));
            dbContext.AppointmentServiceLinks.RemoveRange(
                dbContext.AppointmentServiceLinks.Where(l => l.AppointmentId == appointment.Id));
            dbContext.AppointmentTimeSlotLinks.RemoveRange(
                dbContext.AppointmentTimeSlotLinks.Where(l => l.AppointmentId == appointment.Id));

            // Add new links
            if (input.ProductIds != null)
            {
                dbContext.AppointmentProductLinks.RemoveRange(
                    dbContext.AppointmentProductLinks.Where(l => l.AppointmentId == appointment.Id));

                foreach (var productId in input.ProductIds)
                {
                    dbContext.AppointmentProductLinks.Add(new AppointmentProductLink
                    {
                        AppointmentId = appointment.Id,
                        ProductId = productId
                    });
                }
            }

            if (input.ServiceIds != null)
            {
                dbContext.AppointmentServiceLinks.RemoveRange(
                    dbContext.AppointmentServiceLinks.Where(l => l.AppointmentId == appointment.Id));

                foreach (var serviceId in input.ServiceIds)
                {
                    dbContext.AppointmentServiceLinks.Add(new AppointmentServiceLink
                    {
                        AppointmentId = appointment.Id,
                        ServiceId = serviceId
                    });
                }
            }

            if (input.TimeSlotIds != null)
            {
                dbContext.AppointmentTimeSlotLinks.RemoveRange(
                    dbContext.AppointmentTimeSlotLinks.Where(l => l.AppointmentId == appointment.Id));

                foreach (var timeslotId in input.TimeSlotIds)
                {
                    dbContext.AppointmentTimeSlotLinks.Add(new AppointmentTimeSlotLink
                    {
                        AppointmentId = appointment.Id,
                        TimeSlotId = timeslotId
                    });
                }
            }

            await dbContext.SaveChangesAsync();
            return appointment;
        }

        public async Task<bool> DeleteAppointment(
            int id,
            [Service] StoreDbContext dbContext)
        {
            var appointment = await FindAppointmentOrThrowAsync(id, dbContext);

            dbContext.Appointments.Remove(appointment);
            await dbContext.SaveChangesAsync();
            return true;
        }

        // Private helper to reduce duplication
        private static async Task<Appointment> FindAppointmentOrThrowAsync(int id, StoreDbContext dbContext)
        {
            var appointment = await dbContext.Appointments.FindAsync(id);
            if (appointment == null)
                throw new GraphQLException($"Appointment with id {id} not found.");
            return appointment;
        }
    }
}