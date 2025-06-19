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
    where TEntity : class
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
            IQueryable<TEntity> query = await _repository.GetQueryable();

            // Apply includes
            foreach (var include in request.Includes)
            {
                query = query.Include(include);
            }

            // Combine all predicates with AND
            if (request.Predicates?.Any() == true)
            {
                var parameter = Expression.Parameter(typeof(TEntity), "x");

                Expression combined = null;
                foreach (var predicate in request.Predicates)
                {
                    var visitor = new ReplaceParameterVisitor(predicate.Parameters[0], parameter);
                    var rewritten = visitor.Visit(predicate.Body);

                    combined = combined == null ? rewritten : Expression.AndAlso(combined, rewritten);
                }

                var combinedLambda = Expression.Lambda<Func<TEntity, bool>>(combined, parameter);
                query = query.Where(combinedLambda);
            }

            var entity = await query.FirstOrDefaultAsync(cancellationToken);
            return entity == null ? default : _mapper.Map<TDto>(entity);
        }
    }

    public class ReplaceParameterVisitor : ExpressionVisitor
    {
        private readonly ParameterExpression _oldParameter;
        private readonly ParameterExpression _newParameter;

        public ReplaceParameterVisitor(ParameterExpression oldParameter, ParameterExpression newParameter)
        {
            _oldParameter = oldParameter;
            _newParameter = newParameter;
        }

        protected override Expression VisitParameter(ParameterExpression node)
            => node == _oldParameter ? _newParameter : base.VisitParameter(node);
    }
}
