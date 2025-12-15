using backend.Model;
using backend.Services;
using Microsoft.EntityFrameworkCore;

namespace backend.Schema.DataLoaders
{
    public class AppointmentsByServiceIdDataLoader : GroupedDataLoader<int, Appointment>
    {
        private readonly IDbContextFactory<StoreDbContext> _dbContextFactory;

        public AppointmentsByServiceIdDataLoader(
            IBatchScheduler batchScheduler,
            IDbContextFactory<StoreDbContext> dbContextFactory,
            DataLoaderOptions options)
            : base(batchScheduler, options)
        {
            _dbContextFactory = dbContextFactory;
        }

        protected override async Task<ILookup<int, Appointment>> LoadGroupedBatchAsync(
            IReadOnlyList<int> serviceIds,
            CancellationToken cancellationToken)
        {
            await using var db = _dbContextFactory.CreateDbContext();

            var links = await db.AppointmentServiceLinks
                .Where(link => serviceIds.Contains(link.ServiceId))
                .Include(link => link.Appointment)
                .ToListAsync(cancellationToken);

            return links
                .Where(link => link.Appointment != null)
                .ToLookup(link => link.ServiceId, link => link.Appointment!);
        }
    }
}