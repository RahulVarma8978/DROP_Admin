using CPPA.Application.Common.CQRS.Interfaces;
using MediatR;

namespace CPPA.Application.Common.CQRS.DataDownload
{
    public class UploadJsonAndCsvToAdlsCommand : IRequest<bool>, ICommand<bool>
    {
        public Guid DatabrokerKeyId { get; set; }

        public Guid DataBrokerId { get; set; }

        public UploadJsonAndCsvToAdlsCommand(Guid databrokerKeyId, Guid dataBrokerId)
        {
            DatabrokerKeyId = databrokerKeyId;
            DataBrokerId = dataBrokerId;
        }
    }
}
