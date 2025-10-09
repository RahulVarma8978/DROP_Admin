using CPPA.SharedKernel.Filtering;
using CPPA.SharedKernel.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace CPPA.Application.Common.CQRS
{
    public class ListEntitiesNoTrackingQuery<TEntity, TDto> : IRequest<PaginatedResult<TDto>>
    {
        public int PageNumber { get; }
        public int PageSize { get; }
        public IList<FilterCondition>? Filters { get; }
        public Expression<Func<TEntity, object>>[] Includes { get; }

        public ListEntitiesNoTrackingQuery(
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
