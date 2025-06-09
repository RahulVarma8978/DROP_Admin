using CPPA.Application.Common.CQRS.Interfaces;
using AutoMapper;
using MediatR;
using CPPA.SharedKernel.Interfaces;

namespace CPPA.Application.Common.CQRS
{
    public class GenericCommandHandler<TResult> : CommandHandler<GenericCommand<TResult>, TResult>
    {
        private readonly IGenericRepository<object> _repository;
        private readonly IMapper _mapper;

        public GenericCommandHandler(IGenericRepository<object> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public override async Task<TResult> Handle(GenericCommand<TResult> request, CancellationToken cancellationToken)
        {
            // NOTE: Payload is object, you need to know how to map it dynamically.
            var entity = _mapper.Map<object>(request.Payload);

            var id = await _repository.AddAsync(entity, cancellationToken);

            // Return ID or entity or anything based on your TResult
            return (TResult)id;
        }
    }
}
