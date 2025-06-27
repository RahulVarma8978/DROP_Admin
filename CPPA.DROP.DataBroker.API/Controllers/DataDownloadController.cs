using CPPA.Application.Common.CQRS;
using CPPA.Domain.Entities.CpaaAdmin;
using CPPA.SharedKernel.DTOs.DataBrokers;
using CPPA.SharedKernel.Filtering;
using System.Linq.Expressions;
using System.Threading;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CPPA.Infrastructure.Messaging;
using CPPA.SharedKernel.Interfaces;
using MediatR;
using CPPA.Infrastructure.Identity;
using Microsoft.Extensions.Options;
using CPPA.Domain.Entities.Consumer;
using CPPA.Domain.Entities.Consumers;
using System.Text;
using System.Numerics;
using CPPA.Application.Common.CQRS.DataDownload;

namespace CPPA.DROP.DataBroker.API.Controllers
{
    [AllowAnonymous]
    [Route("api/data")]
    [ApiController]
    public class DataDownloadController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<DataDownloadController> _logger;
        private readonly IMessageBusService _messageBusService;
        private readonly AzureServiceBusOptions _azureServiceBusOptions;
        public DataDownloadController(IMediator mediator, ICurrentUserService currentUserService, ILogger<DataDownloadController> logger, IMessageBusService messageBusService, IOptions<AzureServiceBusOptions> azureServiceBusOptions)
        {
            _mediator = mediator;
            _logger = logger;
            _messageBusService = messageBusService;
            _azureServiceBusOptions = azureServiceBusOptions.Value;
        }

        [HttpGet("download")]
        public async Task<IActionResult> Download(CancellationToken cancellationToken)
        {
            try
            {
                // Access DataBrokerId from HttpContext.Items
                var dataBrokerId = HttpContext.Items["DataBrokerId"]?.ToString();
                var dataBrokerKeyId = HttpContext.Items["DataBrokerKeyId"]?.ToString();

                if (string.IsNullOrEmpty(dataBrokerId) || string.IsNullOrEmpty(dataBrokerKeyId))
                    return Unauthorized();

                await _messageBusService.PublishAsync(
                        message: $"DataBrokerDownload|{dataBrokerId}",
                        payload: dataBrokerKeyId,
                        topicName: _azureServiceBusOptions.TopicName);

                return Ok(await RetrieveData(dataBrokerKeyId, cancellationToken));
            }
            catch (Exception ex)
            {
                _logger.LogError($"Data download failed: {ex.Message}");
                return BadRequest(new { errorMessage = ex.Message });
            }
        }

        [HttpGet("downloadcsv")]
        public async Task<IActionResult> DownloadCSV(CancellationToken cancellationToken)
        {
            try
            {
                // Access DataBrokerId from HttpContext.Items
                var dataBrokerId = HttpContext.Items["DataBrokerId"]?.ToString();
                var dataBrokerKeyId = HttpContext.Items["DataBrokerKeyId"]?.ToString();

                if (string.IsNullOrEmpty(dataBrokerId) || string.IsNullOrEmpty(dataBrokerKeyId))
                    return Unauthorized();

                await _messageBusService.PublishAsync(
                        message: $"DataBrokerDownloadCSV|{dataBrokerId}",
                        payload: dataBrokerKeyId,
                        topicName: _azureServiceBusOptions.TopicName);

                var data = await RetrieveData(dataBrokerKeyId, cancellationToken);

                var csv = GenerateCsv(data);

                var bytes = Encoding.UTF8.GetBytes(csv);
                return File(bytes, "text/csv", $"DatabrokerDownload_{DateTime.Now.ToString("yyyy-MM-dd_HH:mm:ss")}.csv");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Data downloadcsv failed: {ex.Message}");
                return BadRequest(new { errorMessage = ex.Message });
            }
        }

        private async Task<List<DataDownloadDto>> RetrieveData(string dataBrokerKeyId, CancellationToken cancellationToken)
        {
            var databrokerKeyGuid = Guid.Parse(dataBrokerKeyId);

            //Load databroker preferences
            Expression<Func<DataBrokerKey, object>>[] includes =
                {
                    e => e.DataBrokerKeyPreferences
                };

            var dbkQuery = new GetEntityByIdQuery<DataBrokerKey, DataBrokerKeyDto>(databrokerKeyGuid, includes);
            var dataBrokerKeyDto = await _mediator.Send(dbkQuery, cancellationToken);

            //Check for new Drop requests and load them
            var command = new NewRequestsForDatabrokerCommand(dataBrokerKeyDto.DataBrokerId);
            var result = await _mediator.Send(command, cancellationToken);

            //Retrieve all the records for this drop request
            var dataRecords = new List<DataDownloadDto>();

            var dataFilters = new List<FilterCondition>
            {
                new FilterCondition
                {
                    PropertyName = "DataBrokerId",
                    Operator = FilterOperator.Equals,
                    Value = dataBrokerKeyDto.DataBrokerId,
                    LogicalConnector = "AND"
                },
                new FilterCondition
                {
                    PropertyName = "DropRequestStatusId",
                    Operator = FilterOperator.Equals,
                    Value = DropRequestStatusIds.PostedByConsumer,
                }
            };

            //Get Consumer devices
            if (dataBrokerKeyDto.DataBrokerKeyPreferences.Any(p => p.DataPreferenceCodeId == DataPreferenceCodeIds.MobileAdvertizingId))
            {
                var query = new ListEntitiesQuery<ConsumerDeviceDeletionStatus, DataDownloadDto>(
                pageNumber: 1,
                pageSize: 100,
                filters: dataFilters);
                var dataDtos = await _mediator.Send(query, cancellationToken);

                dataRecords.AddRange(dataDtos.Items);
            }

            //Get Consumer emails
            if (dataBrokerKeyDto.DataBrokerKeyPreferences.Any(p => p.DataPreferenceCodeId == DataPreferenceCodeIds.Email))
            {
                var query = new ListEntitiesQuery<ConsumerEmailDeletionStatus, DataDownloadDto>(
                pageNumber: 1,
                pageSize: 100,
                filters: dataFilters);
                var dataDtos = await _mediator.Send(query, cancellationToken);

                dataRecords.AddRange(dataDtos.Items);
            }

            //Get Consumer phones
            if (dataBrokerKeyDto.DataBrokerKeyPreferences.Any(p => p.DataPreferenceCodeId == DataPreferenceCodeIds.PhoneNumber || p.DataPreferenceCodeId == DataPreferenceCodeIds.NamePhoneNumber))
            {
                var query = new ListEntitiesQuery<ConsumerPhonesDeletionStatus, DataDownloadDto>(
                pageNumber: 1,
                pageSize: 100,
                filters: dataFilters);
                var dataDtos = await _mediator.Send(query, cancellationToken);

                dataRecords.AddRange(dataDtos.Items);
            }

            //Get consumer names
            if (dataBrokerKeyDto.DataBrokerKeyPreferences.Any(p => p.DataPreferenceCodeId == DataPreferenceCodeIds.NamePhoneNumber))
            {
                var query = new ListEntitiesQuery<ConsumerNamesDeletionStatus, DataDownloadDto>(
                pageNumber: 1,
                pageSize: 100,
                filters: dataFilters);
                var dataDtos = await _mediator.Send(query, cancellationToken);

                dataRecords.AddRange(dataDtos.Items);
            }

            return dataRecords;
        }

        private string GenerateCsv(IEnumerable<DataDownloadDto> data)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Id,HashedData,DataType"); // header

            foreach (var item in data)
            {
                sb.AppendLine($"{item.Id},{item.HashedData},{item.DataType}");
            }

            return sb.ToString();
        }

        private async Task<bool> LoadDropRequestTables(Guid dataBrokerId, CancellationToken cancellationToken)
        {
            //Check for new Drop requests
            var command = new NewRequestsForDatabrokerCommand(dataBrokerId);
            var result = await _mediator.Send(command, cancellationToken);


            //Load Drop Requests for this databroker
            //var filters = new List<FilterCondition>
            //{
            //    new FilterCondition
            //    {
            //        PropertyName = "DataBrokerId",
            //        Operator = FilterOperator.Equals,
            //        Value = dataBrokerId,
            //        LogicalConnector = "AND"
            //    },
            //    new FilterCondition
            //    {
            //        PropertyName = "DropRequestStatusId",
            //        Operator = FilterOperator.Equals,
            //        Value = DropRequestStatusIds.PostedByConsumer,
            //    }
            //};

            //var drQuery = new ListEntitiesQuery<DropRequestStatus, DropRequestStatusDto>(
            //    pageNumber: 1,
            //    pageSize: 100,
            //    filters: filters);
            //var dropRequests = await _mediator.Send(drQuery, cancellationToken);

            //if(dropRequests != null && dropRequests.Items.Count == 0)
            //{
            //    //Generate records in Consumer**DeletionStatus tables for the corresponding Drop requests
                
            //    //Get all Consumer drop requests

            //}

            return true;
        }
    }
}
