using MediatR;

namespace CPPA.Application.Common.CQRS
{
    /// <summary>
    /// Abstract CommandHandler to allow override for complex business logic.
    /// </summary>
    public abstract class CommandHandler<TCommand, TResult> : IRequestHandler<TCommand, TResult>
        where TCommand : IRequest<TResult>
    {
        public abstract Task<TResult> Handle(TCommand request, CancellationToken cancellationToken);
    }
}
