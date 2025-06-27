using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CPPA.Application.Common.CQRS.Interfaces;
using MediatR;

namespace CPPA.Application.Common.CQRS.DataDownload
{
    public class NewRequestsForDatabrokerCommand : IRequest<bool>, ICommand<bool>
    {
        public Guid DatabrokerId { get; set; }

        public NewRequestsForDatabrokerCommand(Guid databrokerId)
        {
            DatabrokerId = databrokerId;
        }
    }
}
