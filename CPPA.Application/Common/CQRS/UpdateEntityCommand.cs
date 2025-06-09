using MediatR;

namespace CPPA.Application.Common.CQRS
{
    public class UpdateEntityCommand<TEntity, TDto> : IRequest<Unit>
        where TEntity : class
        where TDto : class
    {
        public TDto Dto { get; }

        public UpdateEntityCommand(TDto dto)
        {
            Dto = dto;
        }
    }
}
