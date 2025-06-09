using AutoMapper;
using CPPA.SharedKernel.Interfaces;
using CPPA.SharedKernel.Results;
using MediatR;

namespace CPPA.Application.Common.CQRS
{
    public class ListEntitiesQueryHandler<TEntity, TDto>
        : IRequestHandler<ListEntitiesQuery<TEntity, TDto>, PaginatedResult<TDto>>
        where TEntity : class
        where TDto : class
    {
        private readonly IGenericRepository<TEntity> _repository;
        private readonly IMapper _mapper;

        public ListEntitiesQueryHandler(IGenericRepository<TEntity> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<PaginatedResult<TDto>> Handle(
           ListEntitiesQuery<TEntity, TDto> request,
           CancellationToken cancellationToken)
        {
            var result = await _repository.ListAsync(
                request.PageNumber,
                request.PageSize,
                request.Filters,
                cancellationToken,
                request.Includes);

            var mappedItems = result.Items.Select(item => _mapper.Map<TDto>(item)).ToList();
            return new PaginatedResult<TDto>(mappedItems, result.TotalRecords, request.PageNumber, request.PageSize);
        }
    }
}
