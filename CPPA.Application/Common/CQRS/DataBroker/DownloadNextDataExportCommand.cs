using CPPA.SharedKernel.DTOs.DataBrokers;
using MediatR;

namespace CPPA.Application.Common.CQRS.DataBroker
{
    public class DownloadNextDataExportCommand : IRequest<DataExportDto>
    {
        public Guid DataBrokerId { get; set; }

        public DownloadNextDataExportCommand(Guid dataBrokerId)
        {
            DataBrokerId = dataBrokerId;
        }
    }
}