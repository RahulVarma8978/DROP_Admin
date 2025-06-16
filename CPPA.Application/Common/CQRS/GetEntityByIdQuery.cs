using MediatR;
using System.Linq.Expressions;

namespace CPPA.Application.Common.CQRS
{
    public class GetEntityByIdQuery<TEntity, TDto> : IRequest<TDto>
        where TEntity : class
        where TDto : class
    {
        public Guid Id { get; }
        public Expression<Func<TEntity, object>>[] Includes { get; }

        public GetEntityByIdQuery(
            Guid id,
            params Expression<Func<TEntity, object>>[] includes)
        {
            Id = id;
            Includes = includes;
        }
    }
}
