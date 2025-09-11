using CPPA.SharedKernel.DTOs.Consumers;
using MediatR;

namespace CPPA.Application.Common.CQRS.Consumer
{
    public class UpdateDropRequestFeedbackCommand : IRequest<bool>
    {
        public DropRequestFeedbackUpdateDto FeedbackUpdate { get; set; }

        public UpdateDropRequestFeedbackCommand(DropRequestFeedbackUpdateDto feedbackUpdate)
        {
            FeedbackUpdate = feedbackUpdate;
        }
    }
}