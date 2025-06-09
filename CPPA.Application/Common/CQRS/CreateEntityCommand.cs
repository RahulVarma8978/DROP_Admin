using MediatR;

public class CreateEntityCommand<TEntity, TDto, TResult> : IRequest<TResult>
    where TEntity : class
    where TDto : class
{
    public TDto Dto { get; }

    public CreateEntityCommand(TDto dto)
    {
        Dto = dto;
    }
}
