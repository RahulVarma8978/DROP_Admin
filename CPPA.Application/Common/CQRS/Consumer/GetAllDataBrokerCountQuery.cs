using CPPA.SharedKernel.DTOs.Consumers;
using MediatR;

namespace CPPA.Application.Common.CQRS.Consumer
{
    public class GetAllDataBrokerCountQuery : IRequest<DataBrokerTotalCountDto>
    {
        public Guid RequestId { get; set; }

        public GetAllDataBrokerCountQuery(Guid requestId)
        {
            RequestId = requestId;
        }
    }
}
