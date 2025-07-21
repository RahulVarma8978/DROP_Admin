using MediatR;

namespace CPPA.Application.Common.CQRS
{
    public class UpdateEntityCommandTracking<TEntity, TDto> : IRequest<Unit>
    where TEntity : class
    where TDto : class
    {
        public TDto Dto { get; }
        public string? LookupPropertyName { get; } // e.g. "DataBrokerKeyId"
        public Guid? LookupValue { get; }

        public UpdateEntityCommandTracking(TDto dto, string? lookupPropertyName = null, Guid? lookupValue = null)
        {
            Dto = dto;
            LookupPropertyName = lookupPropertyName;
            LookupValue = lookupValue;
        }
    }

}
