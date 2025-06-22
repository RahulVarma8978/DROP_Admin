using CPPA.Application.Common.CQRS;
using CPPA.Domain.Entities.CpaaAdmin;
using CPPA.Infrastructure.Identity;
using CPPA.SharedKernel.DTOs.Consumers;
using CPPA.SharedKernel.DTOs.DataBrokers;
using CPPA.SharedKernel.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;

namespace CPPA.DROP.Admin.API.Controllers.Consumers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DataBrokerController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<DataBrokerController> _logger;
        private INotificationService _notificationService;
        private readonly IConfiguration _configuration;
        private readonly ICurrentUserService _currentUserService;

        public DataBrokerController(IMediator mediator, ILogger<DataBrokerController> logger, INotificationService notificationService, IConfiguration configuration, ICurrentUserService currentUserService)
        {
            _mediator = mediator;
            _logger = logger;
            _notificationService = notificationService;
            _configuration = configuration;
            _currentUserService = currentUserService;
        }

        [HttpGet("getlist")]
        public async Task<IActionResult> GetDataBrokers(
     [FromQuery] DataBrokerListRequestDto request,
     CancellationToken cancellationToken = default)
        {
            // Create the includes array first
            Expression<Func<DataBroker, object>>[] includes =
            {
        e => e.FinancialYear,
        e => e.StatusCode,
        e => e.DataBrokerUsers,
        e => e.DataBrokerKeys,
    };

            var query = new ListEntitiesQuery<DataBroker, DataBrokerReadDto>(
                pageNumber: request.PageNumber,
                pageSize: request.PageSize,
                filters: null,
                includes: includes);

            var result = await _mediator.Send(query, cancellationToken);
            return Ok(result);
        }

        //[Authorize(Roles = "Roesl,Role2")]

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        {
            //code to read current user role
            var userEmail = _currentUserService.Email;
            var predicates = new List<Expression<Func<DataBrokerUser, bool>>>
                {
                    u => u.LoginEmail == userEmail
                };
            Expression<Func<DataBroker, object>>[] includes =
          {
                e => e.FinancialYear,
                e => e.StatusCode,
                e => e.DataBrokerUsers,
                e => e.DataBrokerKeys,
            };
            var query = new GetEntityByIdQuery<DataBroker, DataBrokerReadDto>(id, includes: includes);
            var result = await _mediator.Send(query, cancellationToken);

            if (result == null)
                return NotFound();

            return Ok(result);
        }



        [HttpGet("snapshot/{id}")]
        public async Task<IActionResult> DataBrokerSnapshot(Guid id, CancellationToken cancellationToken = default)
        {
            try
            {
                Expression<Func<DataBroker, object>>[] includes =
                {
                    e => e.FinancialYear,
                    e => e.StatusCode,
                    e => e.DataBrokerUsers,
                    e => e.DataBrokerKeys,
                };

                var query = new GetEntityByIdQuery<DataBroker, DataBrokerReadDto>(id, includes);
                var dataBroker = await _mediator.Send(query, cancellationToken);

                if (dataBroker == null)
                {
                    return NotFound();
                }

                var snapshot = new DataBrokerSnapshotDto
                {
                    AccountStatus = dataBroker.StatusCode?.Name ?? string.Empty,
                    RegistrationStatus = dataBroker.StatusCode?.Description ?? string.Empty,
                    PaymentStatus = "Not paid", // you may adjust this based on actual logic
                    PaymentAmount = 0,          // same here, pull from PaymentDetails if needed
                    RegistrationDate = dataBroker.RegistrationDate,
                    PaymentDate = DateTime.UtcNow, // or extract from payment records
                    LastActive = dataBroker.UpdatedAt,
                    DownloadDate = dataBroker.UpdatedAt,
                    UploadDate = dataBroker.UpdatedAt
                };

                return Ok(snapshot);
            }
            catch (ArgumentException ex)
            {
                _logger.LogError($"DataBroker Snapshot failed: {ex.Message}");
                return BadRequest(new { errorMessage = ex.Message });
            }
        }


        [HttpPut("profile")]
        public async Task<IActionResult> UpdateProfile(
     [FromBody] DataBrokerProfileUpdateDto dto,
     CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var command = new UpdateEntityCommand<DataBroker, DataBrokerProfileUpdateDto>(dto);
            var response = await _mediator.Send(command, cancellationToken);
            return Ok(response);
        }



        [HttpPut("status")]
        public async Task<IActionResult> UpdateStatus([FromBody] DataBrokerStatusUpdateDto dto, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            Expression<Func<DataBroker, object>>[] includes =
            {
                e => e.FinancialYear,
                e => e.StatusCode,
                e => e.DataBrokerUsers,
                e => e.DataBrokerKeys,
            };

            var query = new GetEntityByIdQuery<DataBroker, DataBrokerReadDto>(dto.Id, includes);
            var dataBroker = await _mediator.Send(query, cancellationToken);

            var statusCodeQuery = new ListEntitiesQuery<LookUpCode, LookUpCodeReadDto>(
                    pageNumber: 1,
                    pageSize: int.MaxValue,
                    filters: null
                );
            var statusCodeQueryResult = await _mediator.Send(statusCodeQuery, cancellationToken);

            var templateQuery = new ListEntitiesQuery<CommunicationTemplate, CommunicationTemplateReadDto>(
                    pageNumber: 1,
                    pageSize: int.MaxValue,
                    filters: null
                );
            var templateQueryResult = await _mediator.Send(templateQuery, cancellationToken);

            if (dataBroker == null)
            {
                return NotFound();
            }

            if (dto.NewCodeName == "Approved")
            {

                var approvedStatus = statusCodeQueryResult.Items
                                    .FirstOrDefault(x => string.Equals(x.CodeName, "Approved", StringComparison.OrdinalIgnoreCase));
                if (approvedStatus != null)
                {
                    dataBroker.StatusCodeId = approvedStatus.Id;
                }

                var templateId = templateQueryResult.Items
                                   .FirstOrDefault(x => string.Equals(x.TemplateName, "Welcome Email After Account Creation is Approved, with Registration Link", StringComparison.OrdinalIgnoreCase));
                var EmailtemplateQuery = new GetEntityByIdQuery<CommunicationTemplate, CommunicationTemplateReadDto>(templateId.Id);

                var emailTemplate = await _mediator.Send(EmailtemplateQuery, cancellationToken);

                var formatter = new EmailTemplateFormatter(emailTemplate.Subject, emailTemplate.Body);

                var placeholders = new Dictionary<string, string>
                    {
                        { "OrganizationName", dataBroker.OrganizationName },
                        { "BusinessName", dataBroker.BusinessName },
                        { "PrimaryWebSite", dataBroker.PrimaryWebSite },
                    { "PrimaryStateCodeId", Convert.ToString(dataBroker.StateCodeId) ?? string.Empty },
                        { "PrimaryEmailAddress", dataBroker.PrimaryEmailAddress },
                        { "PrimaryPhoneNumber", dataBroker.PrimaryPhoneNumber },
                        { "PrimaryAddressComments", dataBroker.PrimaryAddressComments },
                        { "PointOfContactFirstName", dataBroker.PointOfContactFirstName },
                        { "PointOfContactMiddleName", dataBroker.PointOfContactMiddleName },
                        { "PointOfContactLastName", dataBroker.PointOfContactLastName },
                        { "PointOfContactEmailAddress", dataBroker.PointOfContactEmailAddress },
                        { "PointOfContactPhoneNumber", dataBroker.PointOfContactPhoneNumber },
                        { "Year", DateTime.UtcNow.Year.ToString() },
                        { "NextYear", (DateTime.UtcNow.Year + 1).ToString() },
                        { "DueDate", new DateTime(DateTime.UtcNow.Year, 12, 31).ToString("MMMM dd, yyyy") },
                        { "StartDate", new DateTime(DateTime.UtcNow.Year, 7, 1).ToString("MMMM dd, yyyy") },
                        { "ActivationInstructionsLink", "YOUR_ACTIVATION_INSTRUCTIONS_LINK_HERE" },
                        { "RegistrationLink", "YOUR_REGISTRATION_LINK_HERE" },
                        { "AccessFeeLink", "YOUR_ACCESS_FEE_LINK_HERE" }
                    };

                string subject = formatter.FormatSubject(placeholders);
                string body = formatter.FormatBody(placeholders);

                var emails = _configuration["Admin:Emails"];

                if (!string.IsNullOrEmpty(emails))
                {
                    foreach (var email in emails.Split(';'))
                    {
                        if (!string.IsNullOrEmpty(email))
                        {
                            await _notificationService.SendEmailAsync(email, subject, body, true);
                        }
                    }
                }
            }
            else if (dto.NewCodeName == "Deactivated")
            {
                var inactiveStatus = statusCodeQueryResult.Items
                                  .FirstOrDefault(x => string.Equals(x.CodeName, "Inactive", StringComparison.OrdinalIgnoreCase));
                if (inactiveStatus != null)
                {
                    dataBroker.StatusCodeId = inactiveStatus.Id;
                }
            }

            var command = new UpdateEntityCommand<DataBroker, DataBrokerReadDto>(dataBroker);
            var response = await _mediator.Send(command, cancellationToken);

            return Ok(response);
        }



    }
}