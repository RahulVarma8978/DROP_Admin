using AutoMapper;
using CPPA.Domain.Entities.CpaaAdmin;
using CPPA.SharedKernel.DTOs.DataBrokers;
using CPPA.SharedKernel.Interfaces;
using CPPA.SharedKernel.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CPPA.Application.Common.CQRS
{
    public class ListDeletionDataQueryHandler<TEntity>
        : IRequestHandler<ListDeletionDataQuery<TEntity>, PaginatedResult<DataDownloadDto>>
        where TEntity : class
    {
        private readonly IGenericRepository<TEntity> _repo;
        private readonly IMapper _mapper;

        public ListDeletionDataQueryHandler(
            IGenericRepository<TEntity> repo,
            IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<PaginatedResult<DataDownloadDto>> Handle(
            ListDeletionDataQuery<TEntity> request,
            CancellationToken ct)
        {
            var rawPage = await _repo.ListWithJoinAsync<
                DropRequestStatus,  // the “status” table
                Guid,               // ← join key is Guid
                TEntity             // we project back the entity itself
            >(
                request.OuterFilter,
                request.PageNumber,
                request.PageSize,

                // outerKey: the RequestId property on TEntity is a GUID column
                c => EF.Property<Guid>(c, "RequestId"),

                // innerKey: DropRequest.DropRequestId is a GUID
                d => d.DropRequestId,

                // filter by the GUID StatusId
                d => d.DataBrokerId == request.DataBrokerId && d.DropRequestStatusId == request.StatusId,

                // projection: return the entity itself so AutoMapper can map it
                (c, d) => c,

                ct
            );

            // map each entity → DataDownloadDto
            var dtos = rawPage.Items
                .Select(e => _mapper.Map<DataDownloadDto>(e))
                .ToList();

            // return paged DTOs
            return new PaginatedResult<DataDownloadDto>(
                dtos,
                rawPage.TotalRecords,
                rawPage.PageNumber,
                rawPage.PageSize
            );
        }
    }

}