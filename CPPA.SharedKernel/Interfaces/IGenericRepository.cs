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

        Task<PaginatedResult<T>> ListNoTrackingAsync(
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

        Task<T?> GetTrackedByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default,
        Expression<Func<T, object>>[]? includes = null);

        Task<T?> GetTrackedByPredicateAsync(Expression<Func<T, bool>> predicate, bool asNoTracking, CancellationToken cancellationToken = default);

        Task<int> BulkUpdatePagedAsync<TKey>(
        Expression<Func<T, bool>> predicate,
        Func<T, T> updateFactory,
        Expression<Func<T, TKey>> keySelector,
        IEnumerable<string> propertiesToInclude,
        int batchSize = 1000,
        CancellationToken cancellationToken = default
    ) where TKey : IComparable;

        //    Task<int> BulkUpdatePagedAsync<TKey>(
        //    Expression<Func<T, bool>> predicate,
        //    Func<T, T> updateFactory,
        //    Expression<Func<T, TKey>> orderBy,
        //    IEnumerable<string> propertiesToInclude,
        //    int pageSize = 1000,
        //    CancellationToken cancellationToken = default
        //);
        Task<bool> UpdateSingleAsync(
            Expression<Func<T, bool>> predicate,
            Action<T> applyUpdates,
            CancellationToken cancellationToken = default);

        Task<PaginatedResult<TResult>> ListWithJoinAsync<TOther, TKey, TResult>(
        Expression<Func<T, bool>> outerFilter,
        int pageNumber,
        int pageSize,
        Expression<Func<T, TKey>> outerKeySelector,
        Expression<Func<TOther, TKey>> innerKeySelector,
        Expression<Func<TOther, bool>> innerFilter,
        Expression<Func<T, TOther, TResult>> resultSelector,
        CancellationToken cancellationToken = default
            )
        where TOther : class;
    }

}