using backend.Model;
using backend.Services;
using Microsoft.EntityFrameworkCore;

namespace backend.Schema.DataLoaders
{
    public class AppointmentsByProductIdDataLoader : GroupedDataLoader<int, Appointment>
    {
        private readonly IDbContextFactory<StoreDbContext> _dbContextFactory;

        public AppointmentsByProductIdDataLoader(
            IBatchScheduler batchScheduler,
            IDbContextFactory<StoreDbContext> dbContextFactory,
            DataLoaderOptions options)
            : base(batchScheduler, options)
        {
            _dbContextFactory = dbContextFactory;
        }

        protected override async Task<ILookup<int, Appointment>> LoadGroupedBatchAsync(
            IReadOnlyList<int> productIds,
            CancellationToken cancellationToken)
        {
            await using var db = _dbContextFactory.CreateDbContext();

            var links = await db.AppointmentProductLinks
                .Where(link => productIds.Contains(link.ProductId))
                .Include(link => link.Appointment)
                .ToListAsync(cancellationToken);

            return links
                .Where(link => link.Appointment != null)
                .ToLookup(link => link.ProductId, link => link.Appointment!);
        }
    }
}