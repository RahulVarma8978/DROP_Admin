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
                var complaint = await _repository.GetByIdAsync(request.ComplaintId);
                if (complaint == null)
                {
                    _logger.LogWarning("Complaint with ID {ComplaintId} not found", request.ComplaintId);
                    return false;
                }

                complaint.StatusId = request.StatusId;
                complaint.UpdatedAt = DateTime.UtcNow;

                await _repository.UpdateAsync(complaint);

                _logger.LogInformation("Updated complaint {ComplaintId} status to {StatusId}",
                    request.ComplaintId, request.StatusId);

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating complaint {ComplaintId} status", request.ComplaintId);
                return false;
            }
        }
    }
}