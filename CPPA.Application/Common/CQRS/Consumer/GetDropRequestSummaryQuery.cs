using System;
using CPPA.SharedKernel.DTOs.Consumers;
using MediatR;

namespace CPPA.Application.Common.CQRS.Consumer
{
    public class GetDropRequestSummaryQuery : IRequest<DropRequestSummaryDto>
    {
        public Guid ConsumerGuid { get; set; }

        public GetDropRequestSummaryQuery(Guid consumerGuid)
        {
            ConsumerGuid = consumerGuid;
        }
    }
}