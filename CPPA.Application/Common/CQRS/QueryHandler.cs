using MediatR;

namespace CPPA.Application.Common.CQRS
{
    /// <summary>
    /// Abstract QueryHandler to allow override for complex business logic.
    /// </summary>
    public abstract class QueryHandler<TQuery, TResult> : IRequestHandler<TQuery, TResult>
        where TQuery : IRequest<TResult>
    {
        public abstract Task<TResult> Handle(TQuery request, CancellationToken cancellationToken);
    }
}
