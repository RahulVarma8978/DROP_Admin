using CPPA.Application.Common.CQRS.Interfaces;
using MediatR;

namespace CPPA.Application.Common.CQRS
{
    public class GenericQuery<TResult> : IRequest<TResult>, IQuery<TResult>
    {
        public object Payload { get; set; }

        public GenericQuery(object payload)
        {
            Payload = payload;
        }
    }
}
