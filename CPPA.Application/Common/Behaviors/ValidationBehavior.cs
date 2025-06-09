using FluentValidation;
using FluentValidation.Results;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace CPPA.Application.Common.Behaviors
{
    public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
        where TRequest : IRequest<TResponse>
    {
        private readonly IServiceProvider _serviceProvider;

        public ValidationBehavior(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            Console.WriteLine($"[Validation] Handling request: {typeof(TRequest).Name}");

            // 1. Direct validation on TRequest
            var directValidator = _serviceProvider.GetService<IValidator<TRequest>>();
            if (directValidator is not null)
            {
                var context = new ValidationContext<TRequest>(request);
                var result = await directValidator.ValidateAsync(context, cancellationToken);
                if (!result.IsValid)
                {
                    Console.WriteLine("[Validation] TRequest validation failed.");
                    throw new ValidationException(result.Errors);
                }

                Console.WriteLine("[Validation] TRequest validation passed.");
            }

            // 2. If it's a CreateEntityCommand or UpdateEntityCommand, validate the DTO inside
            var requestType = request.GetType();
            if (requestType.IsGenericType &&
                (requestType.Name.StartsWith("CreateEntityCommand") || requestType.Name.StartsWith("UpdateEntityCommand")))
            {
                var dtoProperty = requestType.GetProperty("Dto");
                var dto = dtoProperty?.GetValue(request);

                if (dto is not null)
                {
                    Console.WriteLine($"[Validation] DTO Type: {dto.GetType().Name}");

                    var validatorInterfaceType = typeof(IValidator<>).MakeGenericType(dto.GetType());
                    var validatorInstance = _serviceProvider.GetService(validatorInterfaceType);

                    if (validatorInstance is IValidator validator)
                    {
                        var context = new ValidationContext<object>(dto);
                        var validationResult = await validator.ValidateAsync(context, cancellationToken);

                        if (!validationResult.IsValid)
                        {
                            Console.WriteLine("[Validation] DTO validation failed.");
                            foreach (var failure in validationResult.Errors)
                                Console.WriteLine($" - {failure.PropertyName}: {failure.ErrorMessage}");

                            throw new ValidationException(validationResult.Errors);
                        }

                        Console.WriteLine("[Validation] DTO validation passed.");
                    }
                    else
                    {
                        Console.WriteLine($"[Validation] No validator registered for DTO: {dto.GetType().Name}");
                    }
                }
            }

            return await next();
        }
    }
}
