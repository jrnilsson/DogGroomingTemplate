using backend.Model;
using backend.Services;
using Microsoft.EntityFrameworkCore;

namespace backend.Schema.DataLoaders
{
    public class TimeSlotsByAppointmentIdDataLoader : GroupedDataLoader<int, TimeSlot>
    {
        private readonly IDbContextFactory<StoreDbContext> _dbContextFactory;

        public TimeSlotsByAppointmentIdDataLoader(
            IBatchScheduler batchScheduler,
            IDbContextFactory<StoreDbContext> dbContextFactory,
            DataLoaderOptions options)
            : base(batchScheduler, options)
        {
            _dbContextFactory = dbContextFactory;
        }

        protected override async Task<ILookup<int, TimeSlot>> LoadGroupedBatchAsync(
            IReadOnlyList<int> appointmentIds,
            CancellationToken cancellationToken)
        {
            await using var db = _dbContextFactory.CreateDbContext();

            var links = await db.AppointmentTimeSlotLinks
                .Where(link => appointmentIds.Contains(link.AppointmentId))
                .Include(link => link.TimeSlot)
                .ToListAsync(cancellationToken);

            return links
                .Where(link => link.TimeSlot != null)
                .ToLookup(link => link.AppointmentId, link => link.TimeSlot!);
        }
    }
}