using CPPA.Application.Common.CQRS;
using CPPA.SharedKernel.DTOs.Consumers;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CPPA.DROP.Admin.API.Controllers.Consumers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ConsumerController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ConsumerController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> CreateConsumer([FromBody] ConsumerCreateDto dto, CancellationToken cancellationToken)
        {
            var command = new CreateEntityCommand<Domain.Entities.Consumer.Consumer, ConsumerCreateDto, Guid>(dto);
            var result = await _mediator.Send(command, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = result }, null);
        }

        [HttpPost("getlist")]
        public async Task<IActionResult> GetConsumers(
                                [FromBody] ConsumerListRequestDto request,
                                CancellationToken cancellationToken = default)
        {
            var query = new ListEntitiesQuery<Domain.Entities.Consumer.Consumer, ConsumerReadDto>(
                request.PageNumber,
                request.PageSize);

            var result = await _mediator.Send(query, cancellationToken);
            return Ok(result);
        }


        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        {
            // Temporary placeholder: Can later be replaced with a real GetConsumerQuery
            return Ok(new { id, status = "Stub response" });
        }
    }
}
