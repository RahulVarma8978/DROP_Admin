using CPPA.Application.Common.CQRS.Interfaces;
using AutoMapper;
using MediatR;
using CPPA.SharedKernel.Interfaces;

namespace CPPA.Application.Common.CQRS
{
    public class GenericQueryHandler<TResult> : QueryHandler<GenericQuery<TResult>, TResult>
    {
        private readonly IGenericRepository<object> _repository;
        private readonly IMapper _mapper;

        public GenericQueryHandler(IGenericRepository<object> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public override async Task<TResult> Handle(GenericQuery<TResult> request, CancellationToken cancellationToken)
        {
            // Query by Id (assuming Id is part of Payload)
            // You can customize this based on how your GenericQuery is designed
            var entity = await _repository.GetByIdAsync((Guid)request.Payload, cancellationToken);

            var dto = _mapper.Map<TResult>(entity);

            return dto;
        }
    }
}
