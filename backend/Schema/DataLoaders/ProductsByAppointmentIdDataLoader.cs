using backend.Model;
using backend.Services;
using Microsoft.EntityFrameworkCore;

namespace backend.Schema.DataLoaders
{
    public class ProductsByAppointmentIdDataLoader : GroupedDataLoader<int, Product>
    {
        private readonly IDbContextFactory<StoreDbContext> _dbContextFactory;

        public ProductsByAppointmentIdDataLoader(
            IBatchScheduler batchScheduler,
            IDbContextFactory<StoreDbContext> dbContextFactory,
            DataLoaderOptions options)
            : base(batchScheduler, options)
        {
            _dbContextFactory = dbContextFactory;
        }

        protected override async Task<ILookup<int, Product>> LoadGroupedBatchAsync(
            IReadOnlyList<int> appointmentIds,
            CancellationToken cancellationToken)
        {
            await using var db = _dbContextFactory.CreateDbContext();

            var links = await db.AppointmentProductLinks
                .Where(link => appointmentIds.Contains(link.AppointmentId))
                .Include(link => link.Product)
                .ToListAsync(cancellationToken);

            return links
                .Where(link => link.Product != null)
                .ToLookup(link => link.AppointmentId, link => link.Product!);
        }
    }
}