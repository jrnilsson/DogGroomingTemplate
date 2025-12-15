using backend.Model;
using backend.Services;

namespace backend.Schema.Queries
{
    [ExtendObjectType(typeof(Query))]
    public class TimeSlotQuery
    {
        public async Task<TimeSlot?> GetTimeSlotByIdAsync(int id,[Service] StoreDbContext db)
        {
            var timeslot = await db.TimeSlots.FindAsync(id);
            if (timeslot == null)
            {
                throw new GraphQLException($"TimeSlot with id {id} not found.");
            }
            return timeslot;
        }

        [UsePaging(MaxPageSize = 1000)]
        [UseFiltering]
        [UseSorting]
        public IQueryable<TimeSlot> GetTimeSlots([Service] StoreDbContext db) => db.TimeSlots;
    }
}
