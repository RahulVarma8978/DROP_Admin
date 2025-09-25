using MediatR;
using Microsoft.AspNetCore.Http;

namespace CPPA.Application.Common.CQRS.DataBroker
{
    public class UploadDataPushFilesCommand : IRequest<UploadDataPushFilesResult>
    {
        public Guid DataBrokerId { get; }
        public bool IsNew { get; }                 // true = NEW (update), false = AMEND
        public IFormFileCollection Files { get; }

        public UploadDataPushFilesCommand(Guid brokerId, bool isNew, IFormFileCollection files)
        {
            DataBrokerId = brokerId;
            IsNew = isNew;
            Files = files ?? throw new ArgumentNullException(nameof(files));
        }
    }

    public class UploadDataPushFilesResult
    {
        public List<FileOutcome> Accepted { get; } = new();
        public List<FileOutcome> Rejected { get; } = new();
    }

    public record FileOutcome(string FileName, string Message);
}
