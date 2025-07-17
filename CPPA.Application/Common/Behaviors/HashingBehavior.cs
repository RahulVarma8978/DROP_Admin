using CPPA.SharedKernel.DTOs.Consumers;
using CPPA.SharedKernel.Security;
using MediatR;

namespace CPPA.Application.Common.Behaviors
{
    public class HashingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
            where TRequest : IRequest<TResponse>
    {
        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            var requestType = request.GetType();
            if (requestType.IsGenericType &&
                (requestType.Name.StartsWith("CreateEntityCommand") || requestType.Name.StartsWith("UpdateEntityCommand")))
            {
                var dtoProperty = requestType.GetProperty("Dto");
                var dto = dtoProperty?.GetValue(request);

                try
                {
                    if (dto is ConsumerCreateDto consumerCreateDto)
                    {
                        ConsumerCreateDtoHash.HashAllFields(consumerCreateDto, PartialHashService.ComputePartialHash);
                        dtoProperty?.SetValue(request, dto);
                    }
                    else if (dto is ConsumerReadDto consumerReadDto)
                    {
                        // Handle ConsumerReadDto for UpdateEntityCommand<Consumer, ConsumerReadDto>
                        ConsumerCreateDtoHash.HashAllFields(consumerReadDto, PartialHashService.ComputePartialHash);
                        dtoProperty?.SetValue(request, dto);
                    }
                }
                catch
                {
                    Console.WriteLine("Invalid data format. Please ensure all fields are correctly formatted.");
                }
            }
            return await next();
        }
    }
}