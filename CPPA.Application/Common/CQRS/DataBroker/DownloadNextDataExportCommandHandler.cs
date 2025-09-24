using CPPA.Domain.Entities.CpaaAdmin;
using CPPA.SharedKernel.DTOs.DataBrokers;
using CPPA.SharedKernel.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CPPA.Application.Common.CQRS.DataBroker
{
    public class DownloadNextDataExportCommandHandler
    : IRequestHandler<DownloadNextDataExportCommand, DataExportDto>
    {
        private readonly IGenericRepository<DataExport> _exportRepo;
        private readonly IGenericRepository<DataUpload> _uploadRepo;
        private readonly ILogger<DownloadNextDataExportCommandHandler> _logger;

        public DownloadNextDataExportCommandHandler(
            IGenericRepository<DataExport> exportRepo,
            IGenericRepository<DataUpload> uploadRepo,
            ILogger<DownloadNextDataExportCommandHandler> logger)
        {
            _exportRepo = exportRepo;
            _uploadRepo = uploadRepo;
            _logger = logger;
        }

        public async Task<DataExportDto> Handle(DownloadNextDataExportCommand request, CancellationToken ct)
        {
            var brokerId = request.DataBrokerId;

            var exportsQuery = await _exportRepo.GetQueryable();
            var uploadsQuery = await _uploadRepo.GetQueryable();

            // if DataBroker did not completely respond for the previous download, re-download the same set of records. 
            var lastDownloaded = await exportsQuery
                .Where(x => x.DataBrokerId == brokerId && x.DownloadedAt != null)
                .OrderByDescending(x => x.DownloadedAt)
                .Select(x => new { x.RunId, x.ExportedRecordCount, x.ExportedAt })
                .FirstOrDefaultAsync(ct);

            if (lastDownloaded is not null)
            {
                var responded = await uploadsQuery
                    .Where(u => u.DataBrokerId == brokerId && u.RunId == lastDownloaded.RunId)
                    .SumAsync(u => (int?)u.UpdatedRecordCount, ct) ?? 0;

                if (responded < lastDownloaded.ExportedRecordCount)
                {
                    return new DataExportDto
                    {
                        RunId = lastDownloaded.RunId,
                        ExportedAt = lastDownloaded.ExportedAt,
                        RemainingRecordCount = lastDownloaded.ExportedRecordCount - responded,
                        Message = "Please respond to all the records to download next batch"
                    };
                }
            }

            // 2) Otherwise, move to next pending export (DownloadedAt IS NULL)
            var nextPendingDownload = await exportsQuery
                .Where(x => x.DataBrokerId == brokerId && x.DownloadedAt == null)
                .OrderBy(x => x.ExportedAt)
                .FirstOrDefaultAsync(ct);

            if (nextPendingDownload is null)
            {
                return new DataExportDto
                {
                    RunId = null,
                    ExportedAt = null,
                    RemainingRecordCount = null,
                    Message = "No export is currently available to download."
                };
            }

            nextPendingDownload.DownloadedAt = DateTime.UtcNow;
            await _exportRepo.UpdateAsync(nextPendingDownload);

            return new DataExportDto
            {
                RunId = nextPendingDownload.RunId,
                ExportedAt = nextPendingDownload.ExportedAt,
                RemainingRecordCount = nextPendingDownload.ExportedRecordCount,
                Message = "Files ready for download"
            };
        }
    }
}