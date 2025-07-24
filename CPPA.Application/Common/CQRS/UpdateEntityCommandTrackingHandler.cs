using AutoMapper;
using CPPA.SharedKernel.Interfaces;
using MediatR;
using System.Linq.Expressions;
using System.Reflection;

namespace CPPA.Application.Common.CQRS
{
    public class UpdateEntityCommandTrackingHandler<TEntity, TDto>
    : CommandHandler<UpdateEntityCommandTracking<TEntity, TDto>, Unit>
    where TEntity : class
    where TDto : class
    {
        private readonly IGenericRepository<TEntity> _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public UpdateEntityCommandTrackingHandler(
            IGenericRepository<TEntity> repository,
            IUnitOfWork unitOfWork,
            IMapper mapper)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public override async Task<Unit> Handle(UpdateEntityCommandTracking<TEntity, TDto> request, CancellationToken cancellationToken)
        {
            TEntity? trackedEntity = null;

            if (!string.IsNullOrWhiteSpace(request.LookupPropertyName) && request.LookupValue.HasValue)
            {
                // FK-based predicate
                var parameter = Expression.Parameter(typeof(TEntity), "e");
                var property = Expression.PropertyOrField(parameter, request.LookupPropertyName);
                var constant = Expression.Constant(request.LookupValue.Value);
                var equal = Expression.Equal(property, constant);
                var lambda = Expression.Lambda<Func<TEntity, bool>>(equal, parameter);

                trackedEntity = await _repository.GetTrackedByPredicateAsync(lambda, asNoTracking: false, cancellationToken);
            }
            else
            {
                // Default: use Id from DTO
                var id = GetIdFromDto(request.Dto);
                trackedEntity = await _repository.GetTrackedByIdAsync(id, cancellationToken);
            }

            if (trackedEntity == null)
                throw new KeyNotFoundException($"Entity {typeof(TEntity).Name} not found for update.");

            _mapper.Map(request.Dto, trackedEntity);
            await _repository.UpdateAsync(trackedEntity, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }

        private Guid GetIdFromDto(TDto dto)
        {
            var prop = typeof(TDto).GetProperty("Id", BindingFlags.Public | BindingFlags.Instance);
            if (prop == null)
                throw new InvalidOperationException($"{typeof(TDto).Name} does not contain a public Id property.");

            return (Guid)(prop.GetValue(dto) ?? throw new InvalidOperationException("Id value is null."));
        }
    }

}
