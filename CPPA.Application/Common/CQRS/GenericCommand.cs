using CPPA.Application.Common.CQRS.Interfaces;
using MediatR;

namespace CPPA.Application.Common.CQRS
{
    public class GenericCommand<TResult> : IRequest<TResult>, ICommand<TResult>
    {
        public object Payload { get; set; }

        public GenericCommand(object payload)
        {
            Payload = payload;
        }
    }
}
