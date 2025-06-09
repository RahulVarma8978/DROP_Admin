using CPPA.Application.Common.CQRS;
using CPPA.Domain.Entities.CpaaAdmin;
using CPPA.SharedKernel.DTOs.Consumers;
using CPPA.SharedKernel.DTOs.DataBrokers;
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
    [AllowAnonymous]
    public class DataBrokerController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<DataBrokerController> _logger;

        public DataBrokerController(IMediator mediator, ILogger<DataBrokerController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        [HttpPost("getlist")]
        public async Task<IActionResult> GetDataBrokers(
     [FromBody] DataBrokerListRequestDto request,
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

        [HttpGet("snapshot/{id}")]
        public async Task<IActionResult> DataBrokerSnapshot(Guid id, CancellationToken cancellationToken = default)
        {
            try
            {
                var query = new GetDataBrokerSnapshotQuery(id);
                var response = await _mediator.Send(query, cancellationToken);
                return Ok(response);
            }
            catch (ArgumentException ex)
            {
                _logger.LogError($"DataBroker Snapshot failed: {ex.Message}");
                return BadRequest(new { errorMessage = ex.Message });
            }
        }
    }
}