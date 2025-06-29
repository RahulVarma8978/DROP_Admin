using System.Linq.Expressions;
using CPPA.Application.Common.CQRS.Interfaces;
using MediatR;

namespace CPPA.Application.Common.CQRS
{

    public class GenericQueryList<TEntity, TDto> : IRequest<TDto>, IQuery<TEntity>
    where TEntity : class
    where TDto : class
    {
        public List<Expression<Func<TEntity, bool>>> Predicates { get; }
        public List<Expression<Func<TEntity, object>>> Includes { get; }

        public GenericQueryList(List<Expression<Func<TEntity, bool>>> predicates,
                            List<Expression<Func<TEntity, object>>> includes = null)
        {
            Predicates = predicates ?? new List<Expression<Func<TEntity, bool>>>();
            Includes = includes ?? new List<Expression<Func<TEntity, object>>>();
        }
    }
}