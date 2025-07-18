using CPPA.SharedKernel.DTOs.DataBrokers;
using CPPA.SharedKernel.Results;
using MediatR;

namespace CPPA.Application.Common.CQRS
{
    public class ListDeletionDataQuery<TEntity>
    : IRequest<PaginatedResult<DataDownloadDto>>
    where TEntity : class
    {
        public int PageNumber { get; }
        public int PageSize { get; }
        public Guid StatusId { get; }       // ← Guid here

        public Guid DataBrokerId { get; }
        public ListDeletionDataQuery(int pageNumber, Guid statusId, int pageSize, Guid dataBrokerId)
        {
            PageNumber = pageNumber;
            StatusId = statusId;
            PageSize = pageSize;
            DataBrokerId = dataBrokerId;
        }
    }
}
