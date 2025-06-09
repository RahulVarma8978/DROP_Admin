using AutoMapper;
using CPPA.SharedKernel.Interfaces;
using MediatR;

namespace CPPA.Application.Common.CQRS
{
    public class DeleteEntityCommandHandler<TEntity> : CommandHandler<DeleteEntityCommand<TEntity>, Unit>
        where TEntity : class
    {
        private readonly IGenericRepository<TEntity> _repository;

        public DeleteEntityCommandHandler(IGenericRepository<TEntity> repository)
        {
            _repository = repository;
        }

        public override async Task<Unit> Handle(DeleteEntityCommand<TEntity> request, CancellationToken cancellationToken)
        {
            var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
            if (entity == null)
                throw new Exception($"{typeof(TEntity).Name} with Id {request.Id} not found.");

            await _repository.DeleteAsync(entity, cancellationToken);
            return Unit.Value;
        }
    }
}
