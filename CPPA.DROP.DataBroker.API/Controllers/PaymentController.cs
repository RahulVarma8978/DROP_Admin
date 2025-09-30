using Azure.Core;
using CPPA.Application.Common.CQRS;
using CPPA.Application.Common.CQRS.DataBroker;
using CPPA.Application.Common.Results;
using CPPA.Domain.Entities.CpaaAdmin;
using CPPA.Infrastructure.Messaging;
using CPPA.SharedKernel.DTOs.Consumers;
using CPPA.SharedKernel.DTOs.DataBrokers;
using CPPA.SharedKernel.Filtering;
using CPPA.SharedKernel.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Linq.Expressions;
using System.Threading;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace CPPA.DROP.DataBroker.API.Controllers
{
    [AllowAnonymous]
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ICurrentUserService _currentUserService;
        private readonly ILogger<PaymentController> _logger;
        private readonly IMessageBusService _messageBusService;
        private readonly AzureServiceBusOptions _azureServiceBusOptions;
        private readonly IConfiguration _config;

        private readonly string _actor;
        public PaymentController(IMediator mediator, IConfiguration config, ICurrentUserService currentUserService, ILogger<PaymentController> logger, IMessageBusService messageBusService, IOptions<AzureServiceBusOptions> azureServiceBusOptions)
        {
            _mediator = mediator;
            _currentUserService = currentUserService;
            _logger = logger;
            _messageBusService = messageBusService;
            _azureServiceBusOptions = azureServiceBusOptions.Value;
            _actor = $"{_currentUserService.UserId}:{_currentUserService.UserName}";
            _config = config;

        }

        [HttpGet("dueAmount")]
        public async Task<IActionResult> getDueAmountAsync(CancellationToken cancellationToken)
        {
            try
            {
                var yearQuery = new GenericQueryList<FinancialYear, FinancialYearDto>(
                 predicates: new List<Expression<Func<FinancialYear, bool>>>
                 {
                    u => u.Year == DateTime.Now.Year
                 }
             );

                var finYearDto = await _mediator.Send(yearQuery, cancellationToken);

                return Ok(finYearDto);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Payment Get Due Amount failed: {ex.Message}");
                return BadRequest(new { errorMessage = ex.Message });
            }
        }

        //payment endpoint

        [HttpPost("makepayment")]
        public async Task<IActionResult> MakePayment([FromBody] DatabrokerPaymentCreateDto payment, CancellationToken cancellationToken = default)
        {
            try
            {
                var yearQuery = new GenericQueryList<FinancialYear, FinancialYearDto>(
                predicates: new List<Expression<Func<FinancialYear, bool>>>
                    {
                        u => u.Year == DateTime.Now.Year
                    }
                );

                var finYearDto = await _mediator.Send(yearQuery, cancellationToken);

                payment.FinancialYearId = finYearDto.Id;

                var command = new CreateEntityCommand<DatabrokerPayment, DatabrokerPaymentCreateDto, Guid>(payment);
                await _mediator.Send(command, cancellationToken);

                var query = new GetEntityByIdQuery<CPPA.Domain.Entities.CpaaAdmin.DataBroker, DataBrokerReadDto>(payment.DatabrokerId);
                var dataBrokerDto = await _mediator.Send(query, cancellationToken);

                dataBrokerDto.StatusCodeId = DataBrokerPaymentStatusIds.Paid;

                var databrokerCommand = new UpdateEntityCommand<CPPA.Domain.Entities.CpaaAdmin.DataBroker, DataBrokerReadDto>(dataBrokerDto);
                var response = await _mediator.Send(databrokerCommand, cancellationToken);

                return Ok(true);
            }
            catch (Exception ex)
            {
                _logger.LogError($"DataBroker Create failed: {ex.Message}");
                return BadRequest(new { errorMessage = ex.Message });
            }
        }

        [HttpGet("Result")]
        [HttpPost("Result")]
        public IActionResult Result()
        {
            string sslResultMessage;

            if (HttpContext.Request.Method == "POST")
                sslResultMessage = Request.Form["ssl_result_message"].ToString();
            else
                sslResultMessage = Request.Query["ssl_result_message"].ToString();

            string uiAppBaseUrl = _config["UIBaseUrl"];
            if (string.IsNullOrEmpty(uiAppBaseUrl))
                return BadRequest("UIBaseUrl is not configured.");

            string redirectUrl = $"{uiAppBaseUrl}/paymentresult?ssl_result_message={Uri.EscapeDataString(sslResultMessage)}";

            return Redirect(redirectUrl);
        }

        //[HttpGet("PaymentHistory")]
        //public async Task<IActionResult> getPaymentHistoryAsync(CancellationToken cancellationToken)
        //{
        //    try
        //    {
        //        var yearQuery = new GenericQueryList<FinancialYear, FinancialYearDto>(
        //         predicates: new List<Expression<Func<FinancialYear, bool>>>
        //         {
        //            u => u.Year == DateTime.Now.Year
        //         }
        //     );

        //        var finYearDto = await _mediator.Send(yearQuery, cancellationToken);

        //        return Ok(finYearDto);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError($"Payment Get Due Amount failed: {ex.Message}");
        //        return BadRequest(new { errorMessage = ex.Message });
        //    }
        //}

        [HttpGet("payments/{id:guid}")]
        public async Task<IActionResult> GetDataBrokerPayments(Guid Id, CancellationToken cancellationToken)
        {
            try
            {

                var filters = new List<FilterCondition>
            {
                new FilterCondition
                {
                    PropertyName = "DatabrokerId",
                    Operator = FilterOperator.Equals,
                    Value = Id,
                }

            };

                Expression<Func<CPPA.Domain.Entities.CpaaAdmin.DatabrokerPayment, object>>[] includes =
                  {
                        e => e.FinancialYear,
                        e => e.PaymentStatus,
                        e => e.PaymentType,
                    };

                var query = new ListEntitiesQuery<DatabrokerPayment, DatabrokerPaymentDto>(1, int.MaxValue, filters, includes);

                var userDto = await _mediator.Send(query, cancellationToken);

                await _messageBusService.PublishAsync(
                    message: $"DataBrokerPaymentFetched|{_actor}",
                    payload: userDto,
                    topicName: _azureServiceBusOptions.TopicName);

                return Ok(userDto.Items);
            }
            catch (Exception ex)
            {
                _logger.LogError($"DataBroker Get failed: {ex.Message}");
                return BadRequest(new { errorMessage = ex.Message });
            }
        }


    }
}
