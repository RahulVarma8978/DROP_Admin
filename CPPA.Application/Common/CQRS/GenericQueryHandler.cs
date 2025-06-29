using CPPA.Application.Common.CQRS.Interfaces;
using AutoMapper;
using MediatR;
using CPPA.SharedKernel.Interfaces;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace CPPA.Application.Common.CQRS
{
    //public class GenericQueryHandler<TEntity, TDto> : QueryHandler<GenericQuery<TEntity, TDto>, TDto>
    //        where TEntity : class // Add this constraint
    //        where TDto : class
    //{
    //    private readonly IGenericRepository<TEntity> _repository;
    //    private readonly IMapper _mapper;

    //    public GenericQueryHandler(IGenericRepository<TEntity> repository, IMapper mapper)
    //    {
    //        _repository = repository;
    //        _mapper = mapper;
    //    }

    //    public override async Task<TDto> Handle(GenericQuery<TEntity, TDto> request, CancellationToken cancellationToken)
    //    {
    //        var entityType = typeof(TEntity);

    //        var entities = await _repository.GetQueryable(includeProperties: request.IncludeProperties);

    //        var parameter = Expression.Parameter(entityType, "x");
    //        var property = Expression.Property(parameter, request.QueryField);
    //        var constant = Expression.Constant(request.Payload);
    //        var equality = Expression.Equal(property, Expression.Convert(constant, property.Type));
    //        var lambda = Expression.Lambda<Func<TEntity, bool>>(equality, parameter);

    //        var entity = await entities.FirstOrDefaultAsync(lambda, cancellationToken);

    //        if (entity == null)
    //            return default;

    //        return _mapper.Map<TDto>(entity);
    //    }
    //}

    public class GenericQueryHandler<TEntity, TDto> : QueryHandler<GenericQuery<TEntity, TDto>, TDto>
            where TEntity : class // Add this constraint
            where TDto : class
    {
        private readonly IGenericRepository<TEntity> _repository;
        private readonly IMapper _mapper;

        public GenericQueryHandler(IGenericRepository<TEntity> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public override async Task<TDto> Handle(GenericQuery<TEntity, TDto> request, CancellationToken cancellationToken)
        {
            var entityType = typeof(TEntity);

            var entities = await _repository.GetQueryable(includeProperties: request.IncludeProperties);

            var parameter = Expression.Parameter(entityType, "x");
            var property = Expression.Property(parameter, request.QueryField);
            var constant = Expression.Constant(request.Payload);
            var equality = Expression.Equal(property, Expression.Convert(constant, property.Type));
            var lambda = Expression.Lambda<Func<TEntity, bool>>(equality, parameter);

            var entity = await entities.FirstOrDefaultAsync(lambda, cancellationToken);

            if (entity == null)
                return default;

            return _mapper.Map<TDto>(entity);
        }
    }
}
