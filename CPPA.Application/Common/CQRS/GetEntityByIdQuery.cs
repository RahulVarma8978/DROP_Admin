using MediatR;

namespace CPPA.Application.Common.CQRS
{
    public class GetEntityByIdQuery<TEntity, TDto> : IRequest<TDto>
    {
        public Guid Id { get; }

        public GetEntityByIdQuery(Guid id)
        {
            Id = id;
        }
    }
}
