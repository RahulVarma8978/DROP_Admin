using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CPPA.SharedKernel.DTOs.DataBrokers;
using MediatR;

namespace CPPA.Application.Common.CQRS.DataBroker
{
    public class DataBrokerSnapshotQuery : IRequest<DataBrokerSnapshotDto>
    {
        public Guid BrokerId { get; set; }

        public DataBrokerSnapshotQuery(Guid brokerId)
        {
            BrokerId = brokerId;
        }
    }
}
