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
    {
        public object Payload { get; }
        public string IncludeProperties { get; } // comma-separated list of includes
        public string QueryField { get; }        // e.g., "Email"

        public GenericQuery(object payload, string queryField = "Id", string includeProperties = "")
        {
            Payload = payload;
            QueryField = queryField;
            IncludeProperties = includeProperties;
        }
    }
}
