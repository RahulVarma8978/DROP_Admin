using CPPA.Persistence.Contexts;
using CPPA.SharedKernel.Filtering;
using CPPA.SharedKernel.Interfaces;
using CPPA.SharedKernel.Results;
using EFCore.BulkExtensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Linq.Expressions;

namespace CPPA.Persistence.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        private readonly CPPADbContext _context;
        private readonly DbSet<T> _dbSet;
        private readonly IIncludeProvider<T>? _includeProvider;
        public GenericRepository(CPPADbContext context, IServiceProvider serviceProvider)
        {
            _context = context;
            _dbSet = context.Set<T>();
            _includeProvider = serviceProvider.GetService<IIncludeProvider<T>>();
        }

        public async Task<T?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default, Expression<Func<T, object>>[]? includes = null)

        {
            IQueryable<T> query = _dbSet.AsNoTracking();

            // Apply includes from the provider (if available)
            if (_includeProvider != null)
            {
                foreach (var include in _includeProvider.GetIncludes())
                {
                    query = query.Include(include);
                }
            }

            // Apply method-level includes
            if (includes != null && includes.Any())
            {
                foreach (var include in includes)
                {
                    query = query.Include(include);
                }
            }

            // For primary key lookup with includes, we need to use FirstOrDefault
            // because FindAsync doesn't work with IQueryable
            var keyProperty = _context.Model.FindEntityType(typeof(T))?.FindPrimaryKey()?.Properties[0];
            if (keyProperty == null)
                throw new InvalidOperationException($"Entity {typeof(T).Name} has no primary key defined.");

            return await query.FirstOrDefaultAsync(
                e => EF.Property<Guid>(e, keyProperty.Name) == id,
                cancellationToken);
        }

        public Task<IQueryable<T>> GetQueryable(string includeProperties = "")
        {
            IQueryable<T> query = _context.Set<T>();

            foreach (var includeProperty in includeProperties.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
            {
                query = query.Include(includeProperty.Trim());
            }

            return Task.FromResult(query);
        }
        public async Task<IEnumerable<T>> ListAsync(CancellationToken cancellationToken = default)
        {
            IQueryable<T> query = _dbSet;

            if (_includeProvider != null)
            {
                foreach (var include in _includeProvider.GetIncludes())
                {
                    query = query.Include(include);
                }
            }

            return await query.ToListAsync(cancellationToken);
        }

        public async Task<PaginatedResult<T>> ListAsync(
         int pageNumber,
         int pageSize,
         IList<FilterCondition>? filters = null,
         CancellationToken cancellationToken = default,
         params Expression<Func<T, object>>[] includes)
        {
            IQueryable<T> query = _dbSet;

            // Apply includes from both the provider and direct method call
            if (_includeProvider != null)
            {
                foreach (var include in _includeProvider.GetIncludes())
                {
                    query = query.Include(include);
                }
            }

            // Apply method-level includes
            if (includes != null && includes.Any())
            {
                foreach (var include in includes)
                {
                    query = query.Include(include);
                }
            }

            if (filters != null && filters.Any())
            {
                var predicate = ExpressionBuilder.BuildPredicate<T>(filters);
                query = query.Where(predicate);
            }

            var totalItems = await query.CountAsync(cancellationToken);

            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return new PaginatedResult<T>(items, totalItems, pageNumber, pageSize);
        }

        public async Task<PaginatedResult<T>> ListNoTrackingAsync(
         int pageNumber,
         int pageSize,
         IList<FilterCondition>? filters = null,
         CancellationToken cancellationToken = default,
         params Expression<Func<T, object>>[] includes)
        {
            IQueryable<T> query = _dbSet.AsNoTracking();

            // Apply includes from both the provider and direct method call
            if (_includeProvider != null)
            {
                foreach (var include in _includeProvider.GetIncludes())
                {
                    query = query.Include(include);
                }
            }

            // Apply method-level includes
            if (includes != null && includes.Any())
            {
                foreach (var include in includes)
                {
                    query = query.Include(include);
                }
            }

            if (filters != null && filters.Any())
            {
                var predicate = ExpressionBuilder.BuildPredicate<T>(filters);
                query = query.Where(predicate);
            }

            var totalItems = await query.CountAsync(cancellationToken);

            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return new PaginatedResult<T>(items, totalItems, pageNumber, pageSize);
        }


        public async Task<object> AddAsync(T entity, CancellationToken cancellationToken = default)
        {
            await _dbSet.AddAsync(entity, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            var idProperty = typeof(T).GetProperty("Id");
            if (idProperty == null)
                throw new Exception($"Entity {typeof(T).Name} does not have an 'Id' property.");

            var idValue = idProperty.GetValue(entity);

            if (idValue == null)
                throw new Exception($"Entity {typeof(T).Name} has a null 'Id' after SaveChanges.");

            return idValue;
        }


        public async Task UpdateAsync(T entity, CancellationToken cancellationToken = default)
        {
            _dbSet.Update(entity);
            await _context.SaveChangesAsync(cancellationToken);
            return;
        }

        public async Task DeleteAsync(T entity, CancellationToken cancellationToken = default)
        {
            _dbSet.Remove(entity);
            await _context.SaveChangesAsync(cancellationToken);
            return;
        }

        public async Task<T?> GetTrackedByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default,
        Expression<Func<T, object>>[]? includes = null)
        {
            IQueryable<T> query = _dbSet; // no AsNoTracking()

            // Apply includes from the provider (if available)
            if (_includeProvider != null)
            {
                foreach (var include in _includeProvider.GetIncludes())
                {
                    query = query.Include(include);
                }
            }

            // Apply method-level includes
            if (includes != null && includes.Any())
            {
                foreach (var include in includes)
                {
                    query = query.Include(include);
                }
            }

            // Use EF.Property for PK lookup dynamically
            var keyProperty = _context.Model.FindEntityType(typeof(T))?.FindPrimaryKey()?.Properties[0];
            if (keyProperty == null)
                throw new InvalidOperationException($"Entity {typeof(T).Name} has no primary key defined.");

            return await query.FirstOrDefaultAsync(
                e => EF.Property<Guid>(e, keyProperty.Name) == id,
                cancellationToken);
        }

        public async Task<T?> GetTrackedByPredicateAsync(
        Expression<Func<T, bool>> predicate,
        bool asNoTracking = false,
        CancellationToken cancellationToken = default)
        {
            IQueryable<T> query = _dbSet;

            return await query.FirstOrDefaultAsync(predicate, cancellationToken);
        }

        public async Task<int> BulkUpdatePagedAsync<TKey>(
        Expression<Func<T, bool>> predicate,
        Func<T, T> updateFactory,
        Expression<Func<T, TKey>> keySelector,
        IEnumerable<string> propertiesToInclude,
        int batchSize = 1000,
        CancellationToken cancellationToken = default
        ) where TKey : IComparable
        {
            int totalUpdated = 0;
            bool hasMore = true;
            TKey lastKey = default;
            bool hasLastKey = false;

            // configure bulk options once
            var bulkConfig = new BulkConfig
            {
                PropertiesToInclude = propertiesToInclude.ToList(),
                BatchSize = batchSize,
                BulkCopyTimeout = 0,
                UseTempDB = false
            };

            // Pre‑compile the key selector for in‑memory use
            var keySelectorFunc = keySelector.Compile();

            while (hasMore)
            {
                // Start with base filter
                IQueryable<T> query = _dbSet.Where(predicate);

                // If we've already processed a batch, only take rows with key > lastKey
                if (hasLastKey)
                {
                    // Build e => keySelector(e) > lastKey
                    var param = keySelector.Parameters[0];
                    var body = Expression.GreaterThan(
                                        keySelector.Body,
                                        Expression.Constant(lastKey, typeof(TKey))
                                    );
                    var filter = Expression.Lambda<Func<T, bool>>(body, param);
                    query = query.Where(filter);
                }

                // Order by key, take next batch
                var batch = await query
                    .OrderBy(keySelector)
                    .Take(batchSize)
                    .AsNoTracking()
                    .ToListAsync(cancellationToken);

                if (!batch.Any())
                    break;

                // Apply your updates
                var updates = batch.Select(updateFactory).ToList();
                await _context.BulkUpdateAsync(updates, bulkConfig, cancellationToken: cancellationToken);
                _context.ChangeTracker.Clear();

                totalUpdated += updates.Count;

                // Advance cursor: record the highest key in this batch
                lastKey = keySelectorFunc(batch.Last());
                hasLastKey = true;
            }

            return totalUpdated;
        }


        public async Task<bool> UpdateSingleAsync(
            Expression<Func<T, bool>> predicate,
            Action<T> applyUpdates,
            CancellationToken cancellationToken = default)
        {
            // 1) load with tracking
            var entity = await _dbSet.FirstOrDefaultAsync(predicate, cancellationToken);
            if (entity == null)
                return false;

            // 2) apply updates
            applyUpdates(entity);

            _context.Attach(entity);
            _context.Entry(entity).State = EntityState.Modified;
            // 3) save changes
            await _context.SaveChangesAsync(cancellationToken);

            // 4) detach to avoid tracking conflicts on subsequent calls
            _context.Entry(entity).State = EntityState.Detached;

            return true;
        }

        public async Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default)
            => await _dbSet.AnyAsync(predicate, cancellationToken);

        public async Task<PaginatedResult<TResult>> ListWithJoinAsync<TOther, TKey, TResult>(
        Expression<Func<T, bool>> outerFilter,
        int pageNumber,
        int pageSize,
        Expression<Func<T, TKey>> outerKeySelector,
        Expression<Func<TOther, TKey>> innerKeySelector,
        Expression<Func<TOther, bool>> innerFilter,
        Expression<Func<T, TOther, TResult>> resultSelector,
        CancellationToken ct = default)
        where TOther : class
        {
            var otherSet = _context.Set<TOther>().Where(innerFilter);
            var outerSet = _dbSet.Where(outerFilter);

            var joined = outerSet.Join(
                otherSet,
                outerKeySelector,
                innerKeySelector,
                resultSelector
            );

            var total = await joined.CountAsync(ct);
            var items = await joined
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return new PaginatedResult<TResult>(items, total, pageNumber, pageSize);
        }

    }
}