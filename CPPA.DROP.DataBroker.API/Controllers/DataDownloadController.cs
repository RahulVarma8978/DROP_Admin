using CPPA.Application.Common.CQRS.DataBroker;
using CPPA.Domain.Entities.CpaaAdmin;
using CPPA.SharedKernel.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IO.Compression;

namespace CPPA.DROP.DataBroker.API.Controllers
{
    [AllowAnonymous]
    [Route("api/data")]
    [ApiController]
    public class DataDownloadController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<DataDownloadController> _logger;
        private readonly IBlobStorageService _blobStorageService;
        //private readonly IGenericRepository<DataDownload> _dataDownload;
        public readonly IGenericRepository<DataBrokerUser> _dataBrokerUserRepository;
        public DataDownloadController(IMediator mediator, ILogger<DataDownloadController> logger, IBlobStorageService blobStorageService, IGenericRepository<DataDownload> dataDownload, IGenericRepository<DataBrokerUser> dataBrokerUserRepository)
        {
            _mediator = mediator;
            _logger = logger;
            _blobStorageService = blobStorageService;
            //_dataDownload = dataDownload;
            _dataBrokerUserRepository = dataBrokerUserRepository;
        }

        //[HttpGet("ExportData")]
        //public async Task<IActionResult> ExportData(CancellationToken cancellationToken)
        //{
        //    var dataBrokerId = HttpContext.Items["DataBrokerId"]?.ToString();
        //    var dataBrokerKeyId = HttpContext.Items["DataBrokerKeyId"]?.ToString();

        //    if (string.IsNullOrEmpty(dataBrokerId) || string.IsNullOrEmpty(dataBrokerKeyId))
        //        return Unauthorized();

        //    var dataBrokerKeyGuid = Guid.Parse(dataBrokerKeyId);

        //    try
        //    {
        //        var dbkQuery = new GetEntityByIdQuery<DataBrokerKey, DataBrokerKeyDto>(dataBrokerKeyGuid);
        //        var dataBrokerKeyDto = await _mediator.Send(dbkQuery, cancellationToken);

        //        var dataDownload = await _dataDownload.GetTrackedByPredicateAsync(
        //            d => d.DataBrokerKeyId == dataBrokerKeyGuid,
        //            asNoTracking: true,
        //            cancellationToken);

        //        if (dataDownload == null)
        //        {
        //            return BadRequest(new { errorMessage = "No data download record found." });
        //        }

        //        // Business rule: cannot export if in progress or already completed
        //        if (dataDownload.StatusId != DownloadStatusIds.ReadyForExport &&
        //            dataDownload.StatusId != DownloadStatusIds.ExportFailed)
        //        {
        //            return BadRequest(new { errorMessage = "Cannot start a new export if you have downloaded data already or if export is in progress." });
        //        }

        //        // Enqueue background export
        //        var channel = HttpContext.RequestServices.GetRequiredService<Channel<DataExportWorkItem>>();
        //        await channel.Writer.WriteAsync(new DataExportWorkItem
        //        {
        //            DataBrokerId = dataBrokerKeyDto.DataBrokerId,
        //            DataBrokerKeyId = dataBrokerKeyDto.Id
        //        }, cancellationToken);

        //        // Update status to ExportingData
        //        var statusDto = new DataDownloadStatusDto
        //        {
        //            Id = dataDownload.Id,
        //            DataBrokerKeyId = dataDownload.DataBrokerKeyId,
        //            StatusId = DownloadStatusIds.ExportingData,
        //            CreatedBy = dataDownload.CreatedBy,
        //            CreatedAt = dataDownload.CreatedAt
        //        };

        //        await _mediator.Send(new UpdateEntityCommandTracking<DataDownload, DataDownloadStatusDto>(
        //            statusDto,
        //            lookupPropertyName: "DataBrokerKeyId",
        //            lookupValue: statusDto.DataBrokerKeyId));

        //        return Ok("Data Export Started. You'll receive an email upon completion.");
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "ExportData failed for KeyId={KeyId}", dataBrokerKeyId);
        //        return StatusCode(500, "Failed to start data export. Please try again later.");
        //    }
        //}

        //[HttpGet("downloadJSON")]
        //public async Task<IActionResult> DownloadJSON(CancellationToken cancellationToken)
        //{
        //    var dataBrokerId = HttpContext.Items["DataBrokerId"]?.ToString();
        //    var dataBrokerKeyId = HttpContext.Items["DataBrokerKeyId"]?.ToString();

        //    if (string.IsNullOrEmpty(dataBrokerId) || string.IsNullOrEmpty(dataBrokerKeyId))
        //        return Unauthorized();

        //    var databrokerKeyGuid = Guid.Parse(dataBrokerKeyId);

        //    try
        //    {
        //        var dataDownload = await _dataDownload.GetTrackedByPredicateAsync(
        //            d => d.DataBrokerKeyId == databrokerKeyGuid,
        //            asNoTracking: true,
        //            cancellationToken);

        //        if (dataDownload == null
        //         || !(dataDownload.StatusId == DownloadStatusIds.ReadyForDownload
        //           || dataDownload.StatusId == DownloadStatusIds.DownloadCompleted))
        //        {
        //            return BadRequest(new { errorMessage = "Data is not ready for JSON download." });
        //        }

        //        var files = await _blobStorageService.ListFilesAsync($"{dataBrokerKeyId}_", cancellationToken);
        //        var jsonFile = files.FirstOrDefault(f => f.EndsWith(".json", StringComparison.OrdinalIgnoreCase));
        //        if (jsonFile == null)
        //        {
        //            _logger.LogWarning("No JSON file found for KeyId={KeyId}", dataBrokerKeyId);
        //            return NotFound();
        //        }

        //        _logger.LogInformation("Downloading JSON file {FileName}", jsonFile);
        //        var stream = await _blobStorageService.DownloadAsync(jsonFile, cancellationToken);

        //        if (!(dataDownload.StatusId == DownloadStatusIds.DownloadCompleted))
        //        {
        //            var statusDto = new DataDownloadStatusDto
        //            {
        //                Id = dataDownload.Id,
        //                DataBrokerKeyId = dataDownload.DataBrokerKeyId,
        //                StatusId = DownloadStatusIds.DownloadCompleted,
        //                DownloadAt = DateTime.Now,
        //                CreatedBy = dataDownload.CreatedBy,
        //                CreatedAt = dataDownload.CreatedAt
        //            };

        //            await _mediator.Send(new UpdateEntityCommandTracking<DataDownload, DataDownloadStatusDto>(
        //                statusDto,
        //                lookupPropertyName: "DataBrokerKeyId",
        //                lookupValue: statusDto.DataBrokerKeyId));
        //        }

        //        return File(stream, "application/json", jsonFile);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error downloading JSON export file for key {KeyId}", dataBrokerKeyId);
        //        return StatusCode(500, "Error downloading JSON file.");
        //    }
        //}

        [HttpPost("datapush/{mode}")]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(1_500_000_000)]                  
        [RequestFormLimits(MultipartBodyLengthLimit = 1_500_000_000)]
        public async Task<IActionResult> UploadAsync([FromRoute] string mode, [FromForm] List<IFormFile> files, CancellationToken ct)
        {
            var dataBrokerId = HttpContext.Items["DataBrokerId"]?.ToString();
            var dataBrokerKeyId = HttpContext.Items["DataBrokerKeyId"]?.ToString();

            if (string.IsNullOrEmpty(dataBrokerId) || string.IsNullOrEmpty(dataBrokerKeyId))
                return Unauthorized();

            var isNew =
                string.Equals(mode, "new", StringComparison.OrdinalIgnoreCase) ? true :
                string.Equals(mode, "amend", StringComparison.OrdinalIgnoreCase) ? false :
                (bool?)null;

            if (isNew is null)
                return BadRequest("Mode must be either 'new' or 'amend'.");

            if (files is null || files.Count == 0)
                return BadRequest("No files were provided.");

            var formFiles = new FormFileCollection();
            foreach (var f in files)
                formFiles.Add(f);

            var command = new UploadDataPushFilesCommand(Guid.Parse(dataBrokerId), isNew.Value, formFiles);
            var result = await _mediator.Send(command, ct);

            return Ok(new
            {
                mode = isNew.Value ? "new" : "amend",
                acceptedCount = result.Accepted.Count,
                rejectedCount = result.Rejected.Count,
                accepted = result.Accepted,   
                rejected = result.Rejected   
            });
        }

        [HttpGet("downloadCSV")]
        public async Task<IActionResult> DownloadCSV(CancellationToken cancellationToken)
        {
            var dataBrokerId = HttpContext.Items["DataBrokerId"]?.ToString();
            var dataBrokerKeyId = HttpContext.Items["DataBrokerKeyId"]?.ToString();

            if (string.IsNullOrEmpty(dataBrokerId) || string.IsNullOrEmpty(dataBrokerKeyId))
                return Unauthorized();

            var dataExport = await _mediator.Send(new DownloadNextDataExportCommand(Guid.Parse(dataBrokerId)), cancellationToken);

            if (string.IsNullOrWhiteSpace(dataExport.RunId))
                return NotFound(new { message = dataExport.Message });

            if (dataExport.RemainingRecordCount is int rem)
                Response.Headers["X-Remaining-Records"] = rem.ToString();

            var ts = (dataExport.ExportedAt ?? DateTime.UtcNow).ToString("yyyyMMdd_HHmmss");
            var zipFileName = $"{dataBrokerId}_{dataExport.RunId}_{ts}.zip";

            // Files live under <DataBrokerId>/<RunId>/ relative to the configured Directory
            var prefix = $"{dataBrokerId}/{dataExport.RunId}/";

            try
            {
                var paths = (await _blobStorageService.ListFilesAsync(prefix, cancellationToken)).ToList();
                if (paths.Count == 0)
                {
                    return NotFound(new { message = "Export files are not available yet. Please try again shortly." });
                }

                var ms = new MemoryStream();
                using (var zip = new ZipArchive(ms, ZipArchiveMode.Create, leaveOpen: true))
                {
                    foreach (var path in paths)
                    {
                        await using var src = await _blobStorageService.DownloadAsync(path, cancellationToken);

                        var entryName = Path.GetFileName(path);
                        var entry = zip.CreateEntry(entryName, CompressionLevel.Optimal);
                        await using var dest = entry.Open();
                        await src.CopyToAsync(dest, cancellationToken);
                    }
                }
                ms.Position = 0;

                return File(ms, "application/zip", zipFileName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to stream export ZIP for broker {BrokerId}, run {RunId}", dataBrokerId, dataExport.RunId);
                return StatusCode(500, "Error downloading CSV file.");
            }
        }

    }
}