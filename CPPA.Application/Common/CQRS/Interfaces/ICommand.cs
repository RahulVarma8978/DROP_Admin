namespace CPPA.Application.Common.CQRS.Interfaces
{
    /// <summary>
    /// Marker interface for commands that return a result.
    /// </summary>
    /// <typeparam name="TResult">The type of the result returned by the command.</typeparam>
    public interface ICommand<TResult>
    {
    }
}
