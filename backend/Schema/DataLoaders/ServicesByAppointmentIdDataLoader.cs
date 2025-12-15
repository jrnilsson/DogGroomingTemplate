using backend.Model;
using backend.Services;
using Microsoft.EntityFrameworkCore;

namespace backend.Schema.DataLoaders
{
    public class ServicesByAppointmentIdDataLoader : GroupedDataLoader<int, Service>
    {
        private readonly IDbContextFactory<StoreDbContext> _dbContextFactory;

        public ServicesByAppointmentIdDataLoader(
            IBatchScheduler batchScheduler,
            IDbContextFactory<StoreDbContext> dbContextFactory,
            DataLoaderOptions options)
            : base(batchScheduler, options)
        {
            _dbContextFactory = dbContextFactory;
        }

        protected override async Task<ILookup<int, Service>> LoadGroupedBatchAsync(
            IReadOnlyList<int> appointmentIds,
            CancellationToken cancellationToken)
        {
            await using var db = _dbContextFactory.CreateDbContext();

            var links = await db.AppointmentServiceLinks
                .Where(link => appointmentIds.Contains(link.AppointmentId))
                .Include(link => link.Service)
                .ToListAsync(cancellationToken);

            return links
                .Where(link => link.Service != null)
                .ToLookup(link => link.AppointmentId, link => link.Service!);
        }
    }
}