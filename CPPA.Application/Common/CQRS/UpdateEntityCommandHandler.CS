using AutoMapper;
using CPPA.SharedKernel.Interfaces;
using MediatR;

namespace CPPA.Application.Common.CQRS
{
    public class UpdateEntityCommandHandler<TEntity, TDto> : CommandHandler<UpdateEntityCommand<TEntity, TDto>, Unit>
        where TEntity : class
        where TDto : class
    {
        private readonly IGenericRepository<TEntity> _repository;
        private readonly IMapper _mapper;

        public UpdateEntityCommandHandler(IGenericRepository<TEntity> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public override async Task<Unit> Handle(UpdateEntityCommand<TEntity, TDto> request, CancellationToken cancellationToken)
        {
            var entity = _mapper.Map<TEntity>(request.Dto);
            await _repository.UpdateAsync(entity, cancellationToken);
            return Unit.Value;
        }
    }
}
