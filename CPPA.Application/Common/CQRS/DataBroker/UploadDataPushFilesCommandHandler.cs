using CPPA.Domain.Entities.CpaaAdmin;
using CPPA.SharedKernel.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Text;

namespace CPPA.Application.Common.CQRS.DataBroker
{
    public sealed class UploadDataPushFilesHandler
       : IRequestHandler<UploadDataPushFilesCommand, UploadDataPushFilesResult>
    {
        private readonly IGenericRepository<DataExport> _exportRepo;
        private readonly IGenericRepository<DataUpload> _uploadRepo;
        private readonly IGenericRepository<DataAmend> _amendRepo;
        private readonly IPushStorageService _pushBlob;     // bound to container "databroker-push"
        private readonly Guid _statusUploaded = DataUploadStatusCodeIds.uploaded;     

        public UploadDataPushFilesHandler(
            IGenericRepository<DataExport> exportRepo,
            IGenericRepository<DataUpload> uploadRepo,
            IGenericRepository<DataAmend> amendRepo,
            IPushStorageService pushBlobStorageService)
        {
            _exportRepo = exportRepo;
            _uploadRepo = uploadRepo;
            _amendRepo = amendRepo;
            _pushBlob = pushBlobStorageService;
        }

        public async Task<UploadDataPushFilesResult> Handle(UploadDataPushFilesCommand request, CancellationToken ct)
        {
            var result = new UploadDataPushFilesResult();

            if (request.Files.Count == 0)
            {
                result.Rejected.Add(new FileOutcome("<none>", "No files were provided."));
                return result;
            }

            var toUpload = new List<(string BlobPath, MemoryStream Stream)>();

            foreach (var file in request.Files)
            {
                var (accepted, message) = await ProcessOneFileAsync(
                    file,
                    DataBrokerId: request.DataBrokerId,
                    isNew: request.IsNew,
                    toUpload: toUpload,
                    ct: ct);

                if (accepted) result.Accepted.Add(new FileOutcome(file.FileName, message));
                else result.Rejected.Add(new FileOutcome(file.FileName, message));
            }

            // Upload accepted blobs (DB rows already persisted via AddAsync).
            foreach (var item in toUpload)
            {
                try
                {
                    item.Stream.Position = 0;
                    await _pushBlob.UploadAsync(item.BlobPath, item.Stream, ct);
                }
                finally
                {
                    item.Stream.Dispose();
                }
            }

            return result;
        }

        private async Task<(bool Accepted, string Message)> ProcessOneFileAsync(
            IFormFile file,
            Guid DataBrokerId,
            bool isNew,
            List<(string BlobPath, MemoryStream Stream)> toUpload,
            CancellationToken ct)
        {            var ms = new MemoryStream((int)file.Length);
            await file.CopyToAsync(ms, ct);
            ms.Position = 0;

            if (!TryExtractIdsFromName(file.FileName, out var fileBrokerId, out var runIdNoDashes))
            {
                ms.Dispose();
                return (false, "Invalid filename. Could not extract DataBrokerId and RunId.");
            }

            if (fileBrokerId != DataBrokerId)
            {
                ms.Dispose();
                return (false, "This file does not belong to your account. Check the filename and upload again.");
            }

            // Convert filename RunId (no dashes) to dashed GUID for DB comparisons/inserts
            var runIdDashed = RehydrateRunId(runIdNoDashes);

            // 2) Gating against DataExport
            if (isNew)
            {
                var exportQ = await _exportRepo.GetQueryable();
                var export = await exportQ
                    .Where(e => e.DataBrokerId == DataBrokerId
                             && e.RunId == runIdDashed
                             && e.DownloadedAt != null)
                    .OrderByDescending(e => e.ExportedAt)
                    .FirstOrDefaultAsync(ct);

                if (export is null)
                {
                    ms.Dispose();
                    return (false, "No matching downloaded export found for this DataBrokerId/RunId.");
                }

                // Block if already fully responded: ExportedRecordCount == SUM(UpdatedRecordCount)
                var uploadQ = await _uploadRepo.GetQueryable();
                var updatedSum = await uploadQ
                    .Where(u => u.DataBrokerId == DataBrokerId && u.RunId == runIdDashed)
                    .SumAsync(u => (int?)u.UpdatedRecordCount, ct) ?? 0;

                if (updatedSum == export.ExportedRecordCount)
                {
                    ms.Dispose();
                    return (false, "You have already responded to all records for this run.");
                }
            }
            else
            {
                // AMEND: only requires existence in DataExport
                var exportQ = await _exportRepo.GetQueryable();
                var exists = await exportQ
                    .AnyAsync(e => e.DataBrokerId == DataBrokerId && e.RunId == runIdDashed, ct);

                if (!exists)
                {
                    ms.Dispose();
                    return (false, "No export found for this DataBrokerId/RunId.");
                }
            }

            // 3) Duplicate filename check in the correct table
            if (isNew)
            {
                var uploadQ = await _uploadRepo.GetQueryable();
                var dup = await uploadQ.AnyAsync(u =>
                    u.DataBrokerId == DataBrokerId &&
                    u.RunId == runIdDashed &&
                    u.FileName == file.FileName, ct);

                if (dup)
                {
                    ms.Dispose();
                    return (false, "You already uploaded a file with the same filename for this run.");
                }
            }
            else
            {
                var amendQ = await _amendRepo.GetQueryable();
                var dup = await amendQ.AnyAsync(a =>
                    a.DataBrokerId == DataBrokerId &&
                    a.RunId == runIdDashed &&
                    a.FileName == file.FileName, ct);

                if (dup)
                {
                    ms.Dispose();
                    return (false, "You already uploaded a file with the same filename for this run.");
                }
            }

            // 4) Header must be exactly "Id,Status"
            if (!HasValidHeader(ms))
            {
                ms.Dispose();
                return (false, "Invalid CSV header. Expected: Id,Status");
            }

            // 5) Insert audit row (counts = 0, Status = Uploaded). Let SQL default set UploadedAt/AmendedAt
            if (isNew)
            {
                var row = new DataUpload
                {
                    Id = Guid.NewGuid(),
                    DataBrokerId = DataBrokerId,
                    RunId = runIdDashed,
                    FileName = file.FileName,
                    TotalRecordCount = 0,
                    UpdatedRecordCount = 0,
                    RejectedRecordCount = 0,
                    ProcessedAt = null,
                    Status = _statusUploaded
                };
                await _uploadRepo.AddAsync(row, ct); // persists immediately in your setup

                toUpload.Add((BlobPath: $"Upload/{file.FileName}", Stream: ms));
                return (true, "Accepted. NEW file queued for processing.");
            }
            else
            {
                var row = new DataAmend
                {
                    Id = Guid.NewGuid(),
                    DataBrokerId = DataBrokerId,
                    RunId = runIdDashed,
                    FileName = file.FileName,
                    TotalRecordCount = 0,
                    AmendedRecordCount = 0,
                    RejectedRecordCount = 0,
                    ProcessedAt = null,
                    Status = _statusUploaded
                };
                await _amendRepo.AddAsync(row, ct); // persists immediately in your setup

                toUpload.Add((BlobPath: $"Amend/{file.FileName}", Stream: ms));
                return (true, "Accepted. AMEND file queued for processing.");
            }
        }

        private static bool TryExtractIdsFromName(string fileName, out Guid brokerId, out string runIdNoDashes)
        {
            brokerId = Guid.Empty;
            runIdNoDashes = string.Empty;

            var nameOnly = Path.GetFileName(fileName);
            if (nameOnly.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
                nameOnly = nameOnly[..^4];

            var parts = nameOnly.Split('_', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 6) return false;

            if (!Guid.TryParse(parts[1], out brokerId))
                return false;

            runIdNoDashes = parts[5];
            return Guid.TryParseExact(runIdNoDashes, "N", out _); // must be 32-hex
        }

        // Convert no-dash GUID string (format "N") to dashed ("D") for DB
        private static string RehydrateRunId(string runIdNoDashes)
        {
            if (Guid.TryParseExact(runIdNoDashes, "N", out var g))
                return g.ToString("D");
            throw new ArgumentException("Invalid RunId in filename (expected 32-hex).");
        }

        private static bool HasValidHeader(Stream csvStream)
        {
            csvStream.Position = 0;
            using var reader = new StreamReader(csvStream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true, leaveOpen: true);
            var firstLine = reader.ReadLine() ?? string.Empty;

            // Normalize: remove BOM/quotes/spaces
            var norm = firstLine.Trim('\uFEFF', ' ', '\t').Replace("\"", string.Empty);
            var parts = norm.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
            csvStream.Position = 0;

            if (parts.Length != 2) return false;
            return parts[0].Equals("Id", StringComparison.OrdinalIgnoreCase)
                && parts[1].Equals("Status", StringComparison.OrdinalIgnoreCase);
        }
    }
}
