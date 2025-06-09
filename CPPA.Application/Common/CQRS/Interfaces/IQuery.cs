namespace CPPA.Application.Common.CQRS.Interfaces
{
    /// <summary>
    /// Marker interface for queries that return a result.
    /// </summary>
    /// <typeparam name="TResult">The type of the result returned by the query.</typeparam>
    public interface IQuery<TResult>
    {
    }
}
