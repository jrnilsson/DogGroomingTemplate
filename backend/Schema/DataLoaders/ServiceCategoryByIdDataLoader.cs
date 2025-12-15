using backend.Model;
using backend.Services;
using Microsoft.EntityFrameworkCore;

namespace backend.Schema.DataLoaders
{
    public class ServiceCategoryByIdDataLoader : BatchDataLoader<int, ServiceCategory>
    {
        private readonly IDbContextFactory<StoreDbContext> _dbContextFactory;

        public ServiceCategoryByIdDataLoader(
            IBatchScheduler batchScheduler,
            IDbContextFactory<StoreDbContext> dbContextFactory,
            DataLoaderOptions options)
            : base(batchScheduler, options)
        {
            _dbContextFactory = dbContextFactory;
        }

        protected override async Task<IReadOnlyDictionary<int, ServiceCategory>> LoadBatchAsync(
            IReadOnlyList<int> keys,
            CancellationToken cancellationToken)
        {
            await using var db = _dbContextFactory.CreateDbContext();
            return await db.ServiceCategories
                .Where(c => keys.Contains(c.Id))
                .ToDictionaryAsync(c => c.Id, cancellationToken);
        }
    }
}