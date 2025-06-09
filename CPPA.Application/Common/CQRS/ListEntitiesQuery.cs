using CPPA.SharedKernel.Filtering;
using MediatR;
using CPPA.SharedKernel.Results;
using CPPA.SharedKernel.DTOs.DataBrokers;
using System.Linq.Expressions;

namespace CPPA.Application.Common.CQRS
{
    public class ListEntitiesQuery<TEntity, TDto> : IRequest<PaginatedResult<TDto>>
    {
        public int PageNumber { get; }
        public int PageSize { get; }
        public IList<FilterCondition>? Filters { get; }
        public Expression<Func<TEntity, object>>[] Includes { get; }

        public ListEntitiesQuery(
         int pageNumber,
         int pageSize,
         IList<FilterCondition>? filters = null,
         params Expression<Func<TEntity, object>>[] includes)
        {
            PageNumber = pageNumber;
            PageSize = pageSize;
            Filters = filters;
            Includes = includes;
        }
    }

}
