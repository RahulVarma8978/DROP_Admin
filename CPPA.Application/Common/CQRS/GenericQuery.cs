using System.Linq.Expressions;
using CPPA.Application.Common.CQRS.Interfaces;
using MediatR;

namespace CPPA.Application.Common.CQRS
{
    //public class GenericQuery<TEntity, TDto> : IRequest<TDto>, IQuery<TEntity>
    //{
    //    public object Payload { get; }
    //    public string IncludeProperties { get; } // comma-separated list of includes
    //    public string QueryField { get; }        // e.g., "Email"

    //    public GenericQuery(object payload, string queryField = "Id", string includeProperties = "")
    //    {
    //        Payload = payload;
    //        QueryField = queryField;
    //        IncludeProperties = includeProperties;
    //    }
    //}

    public class GenericQuery<TEntity, TDto> : IRequest<TDto>, IQuery<TEntity>
    where TEntity : class
    where TDto : class
    {
        public List<Expression<Func<TEntity, bool>>> Predicates { get; }
        public List<Expression<Func<TEntity, object>>> Includes { get; }

        public GenericQuery(List<Expression<Func<TEntity, bool>>> predicates,
                            List<Expression<Func<TEntity, object>>> includes = null)
        {
            Predicates = predicates ?? new List<Expression<Func<TEntity, bool>>>();
            Includes = includes ?? new List<Expression<Func<TEntity, object>>>();
        }
    }
}
