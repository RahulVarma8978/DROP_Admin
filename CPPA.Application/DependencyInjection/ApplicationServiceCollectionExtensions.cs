using System.Reflection;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using CPPA.Application.Common.Behaviors;
using CPPA.Application.Validators.Consumers;
using CPPA.Application.Common.CQRS;
using CPPA.Domain.Entities.Consumer;
using CPPA.SharedKernel.DTOs.Consumers;

namespace CPPA.Application.DependencyInjection
{
    public static class ApplicationServiceCollectionExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));
            services.AddScoped<IRequestHandler<CreateEntityCommand<Consumer, ConsumerCreateDto, Guid>, Guid>, CreateEntityCommandHandler<Consumer, ConsumerCreateDto, Guid>>();


            // Register all validators in the same assembly as your DTO validators
            services.AddValidatorsFromAssemblyContaining<ConsumerCreateDtoValidator>();
            services.AddValidatorsFromAssemblyContaining<ConsumerEmailDtoValidator>();
            services.AddValidatorsFromAssemblyContaining<ConsumerPhoneDtoValidator>();
            services.AddValidatorsFromAssemblyContaining<ConsumerDeviceDtoValidator>();
            services.AddValidatorsFromAssemblyContaining<ConsumerNameDtoValidator>();
            services.AddValidatorsFromAssemblyContaining<ConsumerZipCodeDtoValidator>();

            services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(AuthorizationBehavior<,>));

            return services;
        }
    }

}
