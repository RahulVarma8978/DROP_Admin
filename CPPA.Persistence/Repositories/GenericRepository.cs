using CPPA.Persistence.Contexts;
using CPPA.SharedKernel.Filtering;
using CPPA.SharedKernel.Interfaces;
using CPPA.SharedKernel.Results;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;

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

        public async Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default)
            => await _dbSet.AnyAsync(predicate, cancellationToken);
    }
}
