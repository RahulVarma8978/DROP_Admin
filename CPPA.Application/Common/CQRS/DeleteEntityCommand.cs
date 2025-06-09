using MediatR;

namespace CPPA.Application.Common.CQRS
{
    public class DeleteEntityCommand<TEntity> : IRequest<Unit> where TEntity : class
    {
        public Guid Id { get; }

        public DeleteEntityCommand(Guid id)
        {
            Id = id;
        }
    }
}
