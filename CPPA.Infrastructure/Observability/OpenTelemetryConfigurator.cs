using Microsoft.Extensions.DependencyInjection;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

namespace CPPA.Infrastructure.Observability
{
    public static class OpenTelemetryConfigurator
    {
        public static IServiceCollection AddOpenTelemetryTracing(this IServiceCollection services, string serviceName)
        {
            services.AddOpenTelemetry()
                .ConfigureResource(resource => resource
                    .AddService(serviceName))
                .WithTracing(tracerProviderBuilder => tracerProviderBuilder
                    .AddAspNetCoreInstrumentation()
                    .AddHttpClientInstrumentation()
                    .AddSqlClientInstrumentation()
                    .AddConsoleExporter() // For local console output
                );

            return services;
        }
    }
}
