using AutoMapper;
using CPPA.SharedKernel.Interfaces;
using MediatR;

namespace CPPA.Application.Common.CQRS
{
    public class CreateEntityCommandHandler<TEntity, TDto, TResult>
     : CommandHandler<CreateEntityCommand<TEntity, TDto, TResult>, TResult>
     where TEntity : class
     where TDto : class
    {
        private readonly IGenericRepository<TEntity> _repository;
        private readonly IMapper _mapper;

        public CreateEntityCommandHandler(IGenericRepository<TEntity> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public override async Task<TResult> Handle(CreateEntityCommand<TEntity, TDto, TResult> request, CancellationToken cancellationToken)
        {
            var entity = _mapper.Map<TEntity>(request.Dto);
            var result = await _repository.AddAsync(entity, cancellationToken);
            return (TResult)result!;
        }
    }

}
