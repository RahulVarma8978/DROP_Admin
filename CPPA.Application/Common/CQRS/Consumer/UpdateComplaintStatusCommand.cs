using MediatR;

namespace CPPA.Application.Common.CQRS.Consumer
{
    public class UpdateComplaintStatusCommand : IRequest<bool>
    {
        public Guid ComplaintId { get; }
        public Guid StatusId { get; }

        public UpdateComplaintStatusCommand(Guid complaintId, Guid statusId)
        {
            ComplaintId = complaintId;
            StatusId = statusId;
        }
    }
}