using CPPA.Application.Common.CQRS;
using CPPA.Domain.Entities.CpaaAdmin;
using CPPA.SharedKernel.DTOs.DataBrokers;
using CPPA.SharedKernel.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Channels;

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
        private readonly IGenericRepository<DataDownload> _dataDownload;
        public readonly IGenericRepository<DataBrokerUser> _dataBrokerUserRepository;
        public DataDownloadController(IMediator mediator, ILogger<DataDownloadController> logger, IBlobStorageService blobStorageService, IGenericRepository<DataDownload> dataDownload, IGenericRepository<DataBrokerUser> dataBrokerUserRepository)
        {
            _mediator = mediator;
            _logger = logger;
            _blobStorageService = blobStorageService;
            _dataDownload = dataDownload;
            _dataBrokerUserRepository = dataBrokerUserRepository;
        }

        [HttpGet("ExportData")]
        public async Task<IActionResult> ExportData(CancellationToken cancellationToken)
        {
            var dataBrokerId = HttpContext.Items["DataBrokerId"]?.ToString();
            var dataBrokerKeyId = HttpContext.Items["DataBrokerKeyId"]?.ToString();

            if (string.IsNullOrEmpty(dataBrokerId) || string.IsNullOrEmpty(dataBrokerKeyId))
                return Unauthorized();

            var dataBrokerKeyGuid = Guid.Parse(dataBrokerKeyId);

            try
            {
                var dbkQuery = new GetEntityByIdQuery<DataBrokerKey, DataBrokerKeyDto>(dataBrokerKeyGuid);
                var dataBrokerKeyDto = await _mediator.Send(dbkQuery, cancellationToken);

                var dataDownload = await _dataDownload.GetTrackedByPredicateAsync(
                    d => d.DataBrokerKeyId == dataBrokerKeyGuid,
                    asNoTracking: true,
                    cancellationToken);

                if (dataDownload == null)
                {
                    return BadRequest(new { errorMessage = "No data download record found." });
                }

                // Business rule: cannot export if in progress or already completed
                if (dataDownload.StatusId != DownloadStatusIds.ReadyForExport &&
                    dataDownload.StatusId != DownloadStatusIds.ExportFailed)
                {
                    return BadRequest(new { errorMessage = "Cannot start a new export if you have downloaded data already or if export is in progress." });
                }

                // Enqueue background export
                var channel = HttpContext.RequestServices.GetRequiredService<Channel<DataExportWorkItem>>();
                await channel.Writer.WriteAsync(new DataExportWorkItem
                {
                    DataBrokerId = dataBrokerKeyDto.DataBrokerId,
                    DataBrokerKeyId = dataBrokerKeyDto.Id
                }, cancellationToken);

                // Update status to ExportingData
                var statusDto = new DataDownloadStatusDto
                {
                    Id = dataDownload.Id,
                    DataBrokerKeyId = dataDownload.DataBrokerKeyId,
                    StatusId = DownloadStatusIds.ExportingData,
                    CreatedBy = dataDownload.CreatedBy,
                    CreatedAt = dataDownload.CreatedAt
                };

                await _mediator.Send(new UpdateEntityCommandTracking<DataDownload, DataDownloadStatusDto>(
                    statusDto,
                    lookupPropertyName: "DataBrokerKeyId",
                    lookupValue: statusDto.DataBrokerKeyId));

                return Ok("Data Export Started. You'll receive an email upon completion.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "ExportData failed for KeyId={KeyId}", dataBrokerKeyId);
                return StatusCode(500, "Failed to start data export. Please try again later.");
            }
        }

        [HttpGet("downloadJSON")]
        public async Task<IActionResult> DownloadJSON(CancellationToken cancellationToken)
        {
            var dataBrokerId = HttpContext.Items["DataBrokerId"]?.ToString();
            var dataBrokerKeyId = HttpContext.Items["DataBrokerKeyId"]?.ToString();

            if (string.IsNullOrEmpty(dataBrokerId) || string.IsNullOrEmpty(dataBrokerKeyId))
                return Unauthorized();

            var databrokerKeyGuid = Guid.Parse(dataBrokerKeyId);

            try
            {
                var dataDownload = await _dataDownload.GetTrackedByPredicateAsync(
                    d => d.DataBrokerKeyId == databrokerKeyGuid,
                    asNoTracking: true,
                    cancellationToken);

                if (dataDownload == null
                 || !(dataDownload.StatusId == DownloadStatusIds.ReadyForDownload
                   || dataDownload.StatusId == DownloadStatusIds.DownloadCompleted))
                {
                    return BadRequest(new { errorMessage = "Data is not ready for JSON download." });
                }

                var files = await _blobStorageService.ListFilesAsync($"{dataBrokerKeyId}_", cancellationToken);
                var jsonFile = files.FirstOrDefault(f => f.EndsWith(".json", StringComparison.OrdinalIgnoreCase));
                if (jsonFile == null)
                {
                    _logger.LogWarning("No JSON file found for KeyId={KeyId}", dataBrokerKeyId);
                    return NotFound();
                }

                _logger.LogInformation("Downloading JSON file {FileName}", jsonFile);
                var stream = await _blobStorageService.DownloadAsync(jsonFile, cancellationToken);

                if (!(dataDownload.StatusId == DownloadStatusIds.DownloadCompleted))
                {
                    var statusDto = new DataDownloadStatusDto
                    {
                        Id = dataDownload.Id,
                        DataBrokerKeyId = dataDownload.DataBrokerKeyId,
                        StatusId = DownloadStatusIds.DownloadCompleted,
                        DownloadAt = DateTime.Now,
                        CreatedBy = dataDownload.CreatedBy,
                        CreatedAt = dataDownload.CreatedAt
                    };

                    await _mediator.Send(new UpdateEntityCommandTracking<DataDownload, DataDownloadStatusDto>(
                        statusDto,
                        lookupPropertyName: "DataBrokerKeyId",
                        lookupValue: statusDto.DataBrokerKeyId));
                }

                return File(stream, "application/json", jsonFile);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error downloading JSON export file for key {KeyId}", dataBrokerKeyId);
                return StatusCode(500, "Error downloading JSON file.");
            }
        }

        [HttpGet("downloadCSV")]
        public async Task<IActionResult> DownloadCSV(CancellationToken cancellationToken)
        {
            var dataBrokerId = HttpContext.Items["DataBrokerId"]?.ToString();
            var dataBrokerKeyId = HttpContext.Items["DataBrokerKeyId"]?.ToString();

            if (string.IsNullOrEmpty(dataBrokerId) || string.IsNullOrEmpty(dataBrokerKeyId))
                return Unauthorized();

            var databrokerKeyGuid = Guid.Parse(dataBrokerKeyId);
            try
            {
                var dataDownload = await _dataDownload.GetTrackedByPredicateAsync(
                    d => d.DataBrokerKeyId == databrokerKeyGuid,
                    asNoTracking: true,
                    cancellationToken);

                if (dataDownload == null
                 || !(dataDownload.StatusId == DownloadStatusIds.ReadyForDownload
                   || dataDownload.StatusId == DownloadStatusIds.DownloadCompleted))
                {
                    return BadRequest(new { errorMessage = "Data is not ready for JSON download." });
                }

                var files = await _blobStorageService.ListFilesAsync($"{dataBrokerKeyId}_", cancellationToken);
                var zipFile = files.FirstOrDefault(f => f.EndsWith(".zip", StringComparison.OrdinalIgnoreCase));
                if (zipFile == null)
                    return NotFound();

                _logger.LogInformation("Downloading ZIP file {FileName}", zipFile);
                var stream = await _blobStorageService.DownloadAsync(zipFile, cancellationToken);

                if (!(dataDownload.StatusId == DownloadStatusIds.DownloadCompleted))
                {
                    var statusDto = new DataDownloadStatusDto
                    {
                        Id = dataDownload.Id,
                        DataBrokerKeyId = dataDownload.DataBrokerKeyId,
                        StatusId = DownloadStatusIds.DownloadCompleted,
                        DownloadAt = DateTime.Now,
                        CreatedBy = dataDownload.CreatedBy,
                        CreatedAt = dataDownload.CreatedAt,
                    };

                    await _mediator.Send(new UpdateEntityCommandTracking<DataDownload, DataDownloadStatusDto>(
                        statusDto,
                        lookupPropertyName: "DataBrokerKeyId",
                        lookupValue: statusDto.DataBrokerKeyId));
                }

                return File(stream, "application/zip", zipFile);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error downloading CSV export file for key {KeyId}", dataBrokerKeyId);
                return StatusCode(500, "Error downloading CSV file.");
            }
        }
    }
}
