using AutoMapper;
using CPPA.SharedKernel.Interfaces;
using MediatR;

namespace CPPA.Application.Common.CQRS
{
    public class GetEntityByIdQueryHandler<TEntity, TDto>
        : IRequestHandler<GetEntityByIdQuery<TEntity, TDto>, TDto>
        where TEntity : class
        where TDto : class
    {
        private readonly IGenericRepository<TEntity> _repository;
        private readonly IMapper _mapper;

        public GetEntityByIdQueryHandler(IGenericRepository<TEntity> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<TDto> Handle(
            GetEntityByIdQuery<TEntity, TDto> request,
            CancellationToken cancellationToken)
        {
            var entity = await _repository.GetByIdAsync(
                request.Id,
                cancellationToken,
                request.Includes);

            if (entity == null)
                throw new Exception($"{typeof(TEntity).Name} with Id {request.Id} not found.");

            return _mapper.Map<TDto>(entity);
        }
    }
}
