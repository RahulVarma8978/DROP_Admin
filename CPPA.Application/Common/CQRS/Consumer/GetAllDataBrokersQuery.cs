using CPPA.SharedKernel.DTOs.Consumers;
using MediatR;

namespace CPPA.Application.Common.CQRS.Consumer
{
    public class GetAllDataBrokersQuery : IRequest<List<GetAllDataBrokersDto>>
    {
        public Guid RequestId { get; set; }

        public GetAllDataBrokersQuery(Guid requestId)
        {
            RequestId = requestId;
        }
    }
}