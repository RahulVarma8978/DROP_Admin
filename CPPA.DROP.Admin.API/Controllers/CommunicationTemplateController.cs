using CPPA.Application.Common.CQRS;
using CPPA.Domain.Entities.CpaaAdmin;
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

namespace CPPA.DROP.Admin.API.Controllers.CommunicationTemplates
{
    [ApiController]
    [Route("api/[controller]")]
    [AllowAnonymous]
    public class CommunicationTemplateController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<CommunicationTemplateController> _logger;

        public CommunicationTemplateController(
            IMediator mediator,
            ILogger<CommunicationTemplateController> logger)
        {
            _mediator = mediator;
            _logger = logger;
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

            var query = new ListEntitiesQuery<CommunicationTemplate, CommunicationTemplateReadDto>(
                pageNumber: request.PageNumber,
                pageSize: request.PageSize,
                filters: null,
                includes: includes);

            var result = await _mediator.Send(query, cancellationToken);
            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        {
            Expression<Func<CommunicationTemplate, object>>[] includes =
            {
                e => e.StatusCode
            };

            var query = new GetEntityByIdQuery<CommunicationTemplate, CommunicationTemplateReadDto>(id, includes);
            var result = await _mediator.Send(query, cancellationToken);

            if (result == null)
                return NotFound();

            return Ok(result);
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

            return Ok(result);
        }



    }
}