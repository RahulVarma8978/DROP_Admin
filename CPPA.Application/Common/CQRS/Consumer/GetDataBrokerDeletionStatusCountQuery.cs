using CPPA.SharedKernel.DTOs.Consumers;
using MediatR;

namespace CPPA.Application.Common.CQRS.Consumer
{
    public class GetDataBrokerDeletionStatusCountQuery : IRequest<DataBrokerDeletionStatusCountDto>
    {
        public Guid RequestId { get; set; }
        public GetDataBrokerDeletionStatusCountQuery(Guid requestId)
        {
            RequestId = requestId;
        }
    }
}
