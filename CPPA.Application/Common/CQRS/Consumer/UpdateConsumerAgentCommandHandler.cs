using AutoMapper;
using CPPA.Domain.Entities.Consumer;
using CPPA.SharedKernel.DTOs.Consumers;
using CPPA.SharedKernel.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Linq.Expressions;

namespace CPPA.Application.Common.CQRS.Consumer
{
    public class UpdateConsumerAgentCommandHandler : IRequestHandler<UpdateConsumerAgentCommand, ConsumerAgentDto?>
    {
        private readonly IGenericRepository<ConsumerAgent> _consumerAgentRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<UpdateConsumerAgentCommandHandler> _logger;

        public UpdateConsumerAgentCommandHandler(
            IGenericRepository<ConsumerAgent> consumerAgentRepository,
            IMapper mapper,
            ILogger<UpdateConsumerAgentCommandHandler> logger)
        {
            _consumerAgentRepository = consumerAgentRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ConsumerAgentDto?> Handle(UpdateConsumerAgentCommand request, CancellationToken cancellationToken)
        {
            try
            {
                // Find existing agent by ConsumerGuid
                var predicates = new List<Expression<Func<ConsumerAgent, bool>>>
                {
                    a => a.ConsumerGuid == request.ConsumerGuid
                };

                var queryable = await _consumerAgentRepository.GetQueryable();
                var existingAgent = await queryable
                    .Where(predicates.Aggregate((prev, next) => prev.And(next)))
                    .FirstOrDefaultAsync(cancellationToken);

                if (existingAgent != null)
                {
                    // Update existing agent using UpdateSingleAsync
                    var updateSuccess = await _consumerAgentRepository.UpdateSingleAsync(
                        a => a.ConsumerGuid == request.ConsumerGuid,
                        agent =>
                        {
                            if (request.IsActive)
                            {
                                // Only update agent data if IsActive is true
                                agent.FirstName = request.AgentData.FirstName;
                                agent.LastName = request.AgentData.LastName;
                                agent.Email = request.AgentData.Email;
                                agent.BusinessName = request.AgentData.BusinessName;
                            }
                            // Always update IsActive and UpdatedAt
                            agent.IsActive = request.IsActive;
                            agent.UpdatedAt = DateTime.UtcNow;
                        },
                        cancellationToken);

                    if (updateSuccess)
                    {
                        // Return updated data - use existing data if deactivating
                        var updatedAgentDto = new ConsumerAgentDto
                        {
                            Id = existingAgent.Id,
                            ConsumerGuid = request.ConsumerGuid,
                            FirstName = request.IsActive ? request.AgentData.FirstName : existingAgent.FirstName,
                            LastName = request.IsActive ? request.AgentData.LastName : existingAgent.LastName,
                            Email = request.IsActive ? request.AgentData.Email : existingAgent.Email,
                            BusinessName = request.IsActive ? request.AgentData.BusinessName : existingAgent.BusinessName,
                            IsActive = request.IsActive
                        };
                        return updatedAgentDto;
                    }
                }
                else if (request.IsActive)
                {
                    // Create new agent if none exists and IsActive is true
                    var newAgent = new ConsumerAgent
                    {
                        Id = Guid.NewGuid(),
                        ConsumerGuid = request.ConsumerGuid,
                        FirstName = request.AgentData.FirstName,
                        LastName = request.AgentData.LastName,
                        Email = request.AgentData.Email,
                        BusinessName = request.AgentData.BusinessName,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    };

                    await _consumerAgentRepository.AddAsync(newAgent);
                    return _mapper.Map<ConsumerAgentDto>(newAgent);
                }

                // No agent exists and IsActive is false, return null
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating consumer agent for ConsumerGuid: {ConsumerGuid}", request.ConsumerGuid);
                throw;
            }
        }
    }

    // Extension method for combining expressions
    public static class ExpressionExtensions
    {
        public static Expression<Func<T, bool>> And<T>(this Expression<Func<T, bool>> expr1, Expression<Func<T, bool>> expr2)
        {
            var parameter = Expression.Parameter(typeof(T));
            var leftVisitor = new ReplaceExpressionVisitor(expr1.Parameters[0], parameter);
            var left = leftVisitor.Visit(expr1.Body);
            var rightVisitor = new ReplaceExpressionVisitor(expr2.Parameters[0], parameter);
            var right = rightVisitor.Visit(expr2.Body);
            return Expression.Lambda<Func<T, bool>>(Expression.AndAlso(left, right), parameter);
        }
    }

    public class ReplaceExpressionVisitor : ExpressionVisitor
    {
        private readonly Expression _oldValue;
        private readonly Expression _newValue;

        public ReplaceExpressionVisitor(Expression oldValue, Expression newValue)
        {
            _oldValue = oldValue;
            _newValue = newValue;
        }

        public override Expression Visit(Expression node)
        {
            return node == _oldValue ? _newValue : base.Visit(node);
        }
    }
}