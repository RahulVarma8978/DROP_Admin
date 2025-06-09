using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Configuration;
using StackExchange.Redis;
using System;

namespace CPPA.Infrastructure.HealthChecks
{
    public static class HealthCheckRegistration
    {
        public static IServiceCollection AddCustomHealthChecks(this IServiceCollection services, IConfiguration configuration)
        {
            var redisConnectionString = configuration.GetConnectionString("RedisConnection");
            var sqlConnectionString = configuration.GetConnectionString("DefaultConnection");
            var serviceBusConnectionString = configuration.GetConnectionString("AzureServiceBus");

            var healthChecksBuilder = services.AddHealthChecks();

            if (!string.IsNullOrWhiteSpace(sqlConnectionString))
            {
                healthChecksBuilder.AddSqlServer(
                    sqlConnectionString,
                    name: "SQL Server",
                    healthQuery: "SELECT 1;",
                    failureStatus: HealthStatus.Unhealthy,
                    tags: new[] { "db", "sql", "database" });
            }

            if (!string.IsNullOrWhiteSpace(redisConnectionString))
            {
                healthChecksBuilder.AddRedis(
                    redisConnectionString,
                    name: "Redis",
                    failureStatus: HealthStatus.Unhealthy,
                    tags: new[] { "cache", "redis" });
            }

            if (!string.IsNullOrWhiteSpace(serviceBusConnectionString))
            {
                healthChecksBuilder.AddAzureServiceBusTopic(
                    serviceBusConnectionString,
                    topicName: "healthcheck", // (Optional: specify topic)
                    name: "AzureServiceBus",
                    failureStatus: HealthStatus.Unhealthy,
                    tags: new[] { "messaging", "servicebus" });
            }

            // You can add additional custom checks later

            return services;
        }
    }
}
