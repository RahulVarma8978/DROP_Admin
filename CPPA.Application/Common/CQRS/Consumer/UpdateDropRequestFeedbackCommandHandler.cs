using CPPA.Domain.Entities.CpaaAdmin;
using CPPA.SharedKernel.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace CPPA.Application.Common.CQRS.Consumer
{
    public class UpdateDropRequestFeedbackCommandHandler : IRequestHandler<UpdateDropRequestFeedbackCommand, bool>
    {
        private readonly IGenericRepository<DropRequest> _dropRequestRepository;
        private readonly ILogger<UpdateDropRequestFeedbackCommandHandler> _logger;

        public UpdateDropRequestFeedbackCommandHandler(
            IGenericRepository<DropRequest> dropRequestRepository,
            ILogger<UpdateDropRequestFeedbackCommandHandler> logger)
        {
            _dropRequestRepository = dropRequestRepository;
            _logger = logger;
        }

        public async Task<bool> Handle(UpdateDropRequestFeedbackCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var feedbackUpdate = request.FeedbackUpdate;

                var result = await _dropRequestRepository.UpdateSingleAsync(
                    dr => dr.Id == feedbackUpdate.Id,
                    dropRequest =>
                    {
                        if (feedbackUpdate.Rating.HasValue)
                            dropRequest.Rating = feedbackUpdate.Rating.Value;

                        if (!string.IsNullOrEmpty(feedbackUpdate.Feedback))
                            dropRequest.Feedback = feedbackUpdate.Feedback;

                        if (feedbackUpdate.IsNotify.HasValue)
                            dropRequest.IsNotify = feedbackUpdate.IsNotify.Value;

                        if (feedbackUpdate.IsSubscribe.HasValue)
                            dropRequest.IsSubscribe = feedbackUpdate.IsSubscribe.Value;

                        if (feedbackUpdate.IncludeFutureDB.HasValue)
                            dropRequest.IncludeFutureDB = feedbackUpdate.IncludeFutureDB.Value;

                        dropRequest.UpdatedAt = DateTime.UtcNow;
                    },
                    cancellationToken);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating drop request feedback for ID {request.FeedbackUpdate.Id}");
                return false;
            }
        }
    }
}