using backend.Model;
using backend.Model.Input;
using backend.Schema.InputTypes;
using backend.Services;
using HotChocolate;
using HotChocolate.Types;

namespace backend.Schema.Mutations
{
    [ExtendObjectType(typeof(Mutation))]
    public class TimeSlotMutation
    {
        public async Task<TimeSlot> AddTimeSlot(
            TimeSlotInput input,
            [Service] StoreDbContext dbContext)
        {
            var timeslot = new TimeSlot
            {
                Date = input.Date,
                StartTime = input.StartTime,
                EndTime = input.EndTime,
                IsEnabled = input.IsEnabled
            };

            dbContext.TimeSlots.Add(timeslot);
            await dbContext.SaveChangesAsync();
            return timeslot;
        }

        public async Task<TimeSlot> UpdateTimeSlot(
            int id,
            TimeSlotInput input,
            [Service] StoreDbContext dbContext)
        {
            var timeslot = await FindTimeSlotOrThrowAsync(id, dbContext);

            timeslot.Date = input.Date;
            timeslot.StartTime = input.StartTime;
            timeslot.EndTime = input.EndTime;
            timeslot.IsEnabled = input.IsEnabled;
            await dbContext.SaveChangesAsync();
            return timeslot;
        }

        public async Task<bool> DeleteTimeSlot(
            int id,
            [Service] StoreDbContext dbContext)
        {
            var timeslot = await FindTimeSlotOrThrowAsync(id, dbContext);

            dbContext.TimeSlots.Remove(timeslot);
            await dbContext.SaveChangesAsync();
            return true;
        }

        // Private helper to reduce duplication
        private static async Task<TimeSlot> FindTimeSlotOrThrowAsync(int id, StoreDbContext dbContext)
        {
            var timeslot = await dbContext.TimeSlots.FindAsync(id);
            if (timeslot == null)
                throw new GraphQLException($"TimeSlot with id {id} not found.");
            return timeslot;
        }
    }
}