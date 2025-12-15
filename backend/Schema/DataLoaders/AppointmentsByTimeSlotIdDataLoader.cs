using backend.Model;
using backend.Services;
using Microsoft.EntityFrameworkCore;

namespace backend.Schema.DataLoaders
{
    public class AppointmentsByTimeSlotIdDataLoader : GroupedDataLoader<int, Appointment>
    {
        private readonly IDbContextFactory<StoreDbContext> _dbContextFactory;

        public AppointmentsByTimeSlotIdDataLoader(
            IBatchScheduler batchScheduler,
            IDbContextFactory<StoreDbContext> dbContextFactory,
            DataLoaderOptions options)
            : base(batchScheduler, options)
        {
            _dbContextFactory = dbContextFactory;
        }

        protected override async Task<ILookup<int, Appointment>> LoadGroupedBatchAsync(
            IReadOnlyList<int> TimeSlotIds,
            CancellationToken cancellationToken)
        {
            await using var db = _dbContextFactory.CreateDbContext();

            var links = await db.AppointmentTimeSlotLinks
                .Where(link => TimeSlotIds.Contains(link.TimeSlotId))
                .Include(link => link.Appointment)
                .ToListAsync(cancellationToken);

            return links
                .Where(link => link.Appointment != null)
                .ToLookup(link => link.TimeSlotId, link => link.Appointment!);
        }
    }
}