using CPPA.SharedKernel.DTOs.Consumers;
using MediatR;

namespace CPPA.Application.Common.CQRS.Consumer
{
    public class UpdateConsumerAgentCommand : IRequest<ConsumerAgentDto?>
    {
        public Guid ConsumerGuid { get; set; }
        public ConsumerAgentDto AgentData { get; set; }
        public bool IsActive { get; set; }

        public UpdateConsumerAgentCommand(Guid consumerGuid, ConsumerAgentDto agentData, bool isActive)
        {
            ConsumerGuid = consumerGuid;
            AgentData = agentData;
            IsActive = isActive;
        }
    }
}