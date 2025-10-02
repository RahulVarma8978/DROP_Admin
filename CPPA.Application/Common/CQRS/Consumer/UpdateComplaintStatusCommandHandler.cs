using CPPA.Domain.Entities.Consumer;
using CPPA.SharedKernel.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace CPPA.Application.Common.CQRS.Consumer
{
    public class UpdateComplaintStatusCommandHandler : IRequestHandler<UpdateComplaintStatusCommand, bool>
    {
        private readonly IGenericRepository<Complaint> _repository;
        private readonly ILogger<UpdateComplaintStatusCommandHandler> _logger;

        public UpdateComplaintStatusCommandHandler(
            IGenericRepository<Complaint> repository,
            ILogger<UpdateComplaintStatusCommandHandler> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<bool> Handle(UpdateComplaintStatusCommand request, CancellationToken cancellationToken)
        {
            try
            {
                // Use UpdateSingleAsync pattern like UpdateConsumerAgentCommandHandler
                var updateSuccess = await _repository.UpdateSingleAsync(
                    complaint => complaint.Id == request.ComplaintId,
                    complaint =>
                    {
                        complaint.StatusId = request.StatusId;
                        complaint.UpdatedAt = DateTime.UtcNow;
                    },
                    cancellationToken);

                if (updateSuccess)
                {
                    _logger.LogInformation("Updated complaint {ComplaintId} status to {StatusId}",
                        request.ComplaintId, request.StatusId);
                    return true;
                }
                else
                {
                    _logger.LogWarning("Complaint with ID {ComplaintId} not found or update failed", request.ComplaintId);
                    return false;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating complaint {ComplaintId} status", request.ComplaintId);
                return false;
            }
        }
    }
}