using CPPA.SharedKernel.Filtering;
using CPPA.SharedKernel.Results;
using System.Linq.Expressions;

namespace CPPA.SharedKernel.Interfaces
{
    public interface IGenericRepository<T> where T : class
    {
        Task<T?> GetByIdAsync(
            Guid id,
             CancellationToken cancellationToken = default,
            Expression<Func<T, object>>[]? includes = null);
        Task<IEnumerable<T>> ListAsync(CancellationToken cancellationToken = default);
        Task<PaginatedResult<T>> ListAsync(
         int pageNumber,
         int pageSize,
         IList<FilterCondition>? filters = null,
         CancellationToken cancellationToken = default,
         params Expression<Func<T, object>>[] includes);
        Task<object> AddAsync(T entity, CancellationToken cancellationToken = default);

        Task UpdateAsync(T entity, CancellationToken cancellationToken = default);
        Task DeleteAsync(T entity, CancellationToken cancellationToken = default);
        Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default);

        Task<IQueryable<T>> GetQueryable(string includeProperties = "");
    }

}