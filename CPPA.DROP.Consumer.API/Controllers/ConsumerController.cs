using CPPA.Application.Common.CQRS;
using CPPA.Domain.Entities.Consumer;
using CPPA.SharedKernel.DTOs.Consumers;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CPPA.DROP.Consumer.API.Controllers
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

        [HttpPost("CreateConsumer")]
        [AllowAnonymous]
        public async Task<IActionResult> CreateConsumer([FromBody] ConsumerCreateDto dto, CancellationToken cancellationToken)
        {
            foreach (var name in dto.Names)
                name.DeletionStatusId = DeletionStatusIds.ReadyForDeletion;

            foreach (var email in dto.Emails)
                email.DeletionStatusId = DeletionStatusIds.ReadyForDeletion;

            foreach (var device in dto.Devices)
                device.DeletionStatusId = DeletionStatusIds.ReadyForDeletion;

            foreach (var zip in dto.ZipCodes)
                zip.DeletionStatusId = DeletionStatusIds.ReadyForDeletion;

            foreach (var phone in dto.Phones)
                phone.DeletionStatusId = DeletionStatusIds.ReadyForDeletion;

            dto.ConsumerStatusId = ConsumerStatusIds.Active;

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
            var query = new GetEntityByIdQuery<Domain.Entities.Consumer.Consumer, ConsumerReadDto>(id);

            var result = await _mediator.Send(query, cancellationToken);

            return Ok(result);
        }
    }
}
