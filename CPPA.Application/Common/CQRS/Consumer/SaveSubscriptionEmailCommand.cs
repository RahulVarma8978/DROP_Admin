using CPPA.SharedKernel.DTOs.Consumers;
using MediatR;

namespace CPPA.Application.Common.CQRS.Consumer
{
    public class SaveSubscriptionEmailCommand : IRequest<int>
    {
        public SubscriptionemailDTO SubscriptionEmail { get; }

        public SaveSubscriptionEmailCommand(SubscriptionemailDTO subscriptionEmail)
        {
            SubscriptionEmail = subscriptionEmail;
        }
    }
}