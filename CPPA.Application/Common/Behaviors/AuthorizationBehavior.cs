using MediatR;

namespace CPPA.Application.Common.Behaviors
{
    public class AuthorizationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
        where TRequest : IRequest<TResponse>
    {
        // You can inject services like IUserContext here if needed

        public AuthorizationBehavior()
        {
        }

        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            // You can implement role/claims checking here based on your needs

            // Example: If some custom attribute [Authorize(Roles="Admin")] is missing, you can throw error here
            return await next();
        }
    }
}
