using CPPA.Application.Common.CQRS.Interfaces;
using MediatR;

namespace CPPA.Application.Common.CQRS.DataDownload
{
    public class NewRequestsForDatabrokerCommand : IRequest<bool>, ICommand<bool>
    {
        public Guid DatabrokerId { get; set; }
        public Guid DataBrokerKeyId { get; set; }

        public NewRequestsForDatabrokerCommand(Guid databrokerId, Guid dataBrokerKeyId)
        {
            DatabrokerId = databrokerId;
            DataBrokerKeyId = dataBrokerKeyId;
        }
    }
}
