using CPPA.Application.Common.CQRS;
using CPPA.Domain.Entities.CpaaAdmin;
using CPPA.Infrastructure.Identity;
using CPPA.Infrastructure.Messaging;
using CPPA.SharedKernel.DTOs.CppaUsers;
using CPPA.SharedKernel.DTOs.DataBrokers;
using CPPA.SharedKernel.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;

namespace CPPA.DROP.Admin.API.Controllers.CommunicationTemplates
{
    [ApiController]
    [Route("api/[controller]")]
    [AllowAnonymous]
    public class CommunicationTemplateController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<CommunicationTemplateController> _logger;
        private readonly string _actor;
        private readonly AzureServiceBusOptions _azureServiceBusOptions;
        private readonly ICurrentUserService _currentUserService;
        private readonly IMessageBusService _messageBusService;

        public CommunicationTemplateController(IMediator mediator, ILogger<CommunicationTemplateController> logger, IOptions<AzureServiceBusOptions> azureServiceBusOptions, ICurrentUserService currentUserService, IMessageBusService messageBusService)
        {
            _mediator = mediator;
            _logger = logger;
            _azureServiceBusOptions = azureServiceBusOptions.Value;
            _currentUserService = currentUserService;
            _messageBusService = messageBusService;
            _actor = $"{_currentUserService.UserId}:{_currentUserService.UserName}";
        }

        [HttpGet("getlist")]
        public async Task<IActionResult> GetCommunicationTemplates(
            [FromQuery] CommunicationTemplateListRequestDto request,
            CancellationToken cancellationToken = default)
        {
            Expression<Func<CommunicationTemplate, object>>[] includes =
            {
                e => e.StatusCode
            };
            try
            {

                var query = new ListEntitiesQuery<CommunicationTemplate, CommunicationTemplateReadDto>(
                    pageNumber: request.PageNumber,
                    pageSize: request.PageSize,
                    filters: null,
                    includes: includes);

                var result = await _mediator.Send(query, cancellationToken);


                await _messageBusService.PublishAsync(
                    message: $"CommunicationTemplateGetList|{_actor}",
                    payload: result,
                    topicName: _azureServiceBusOptions.TopicName);


                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError($"GetCommunicationTemplates getlist failed: {ex.Message}");

                return BadRequest(new { errorMessage = ex.Message });
            }
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        {
            Expression<Func<CommunicationTemplate, object>>[] includes =
            {
                e => e.StatusCode
            };

            try
            {

                var query = new GetEntityByIdQuery<CommunicationTemplate, CommunicationTemplateReadDto>(id, includes);
                var result = await _mediator.Send(query, cancellationToken);

                if (result == null)
                    return NotFound();


                await _messageBusService.PublishAsync(
                    message: $"CommunicationTemplateGetById|{_actor}",
                    payload: result,
                    topicName: _azureServiceBusOptions.TopicName);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError($"GetCommunicationTemplates GetById failed: {ex.Message}");

                return BadRequest(new { errorMessage = ex.Message });
            }

        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdateTemplate(
     [FromBody] CommunicationTemplateUpdateDto dto,
     CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Step 1: Get existing data (Read DTO)
            Expression<Func<CommunicationTemplate, object>>[] includes =
           {
                e => e.StatusCode
            };

            try
            {
                var query = new GetEntityByIdQuery<CommunicationTemplate, CommunicationTemplateReadDto>(dto.Id, includes);
                var existingDto = await _mediator.Send(query, cancellationToken);

                if (existingDto == null)
                {
                    return NotFound($"Communication Template with ID {dto.Id} not found.");
                }

                // Step 2: Merge only updated fields
                existingDto.TemplateName = dto.TemplateName;
                existingDto.Subject = dto.Subject;
                existingDto.Body = dto.Body;
                existingDto.StatusCodeId = dto.StatusCodeId;
                existingDto.IsActive = dto.IsActive;
                existingDto.RowVersion = dto.RowVersion;
                existingDto.UpdatedBy = dto.UpdatedBy;
                existingDto.UpdatedAt = DateTime.UtcNow;

                // Step 3: Send update command with ReadDto (AutoMapper will convert internally)
                var command = new UpdateEntityCommand<CommunicationTemplate, CommunicationTemplateReadDto>(existingDto);
                var result = await _mediator.Send(command, cancellationToken);


                await _messageBusService.PublishAsync(
                    message: $"CommunicationTemplateUpdateTemplate|{_actor}",
                    payload: result,
                    topicName: _azureServiceBusOptions.TopicName);


                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError($"GetCommunicationTemplates UpdateTemplate failed: {ex.Message}");

                return BadRequest(new { errorMessage = ex.Message });
            }
        }
    }
}