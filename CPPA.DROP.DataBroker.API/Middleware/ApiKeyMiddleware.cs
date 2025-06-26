using CPPA.Application.Common.CQRS.DataBroker;
using System.Threading;
using CPPA.Application.Common.CQRS.DataDownload;
using CPPA.Infrastructure.Messaging;
using CPPA.SharedKernel.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.Extensions.Options;

namespace CPPA.DROP.DataBroker.API.Middleware
{
    public class ApiKeyMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ApiKeyMiddleware> _logger;
        private readonly IMessageBusService _messageBusService;
        private readonly AzureServiceBusOptions _azureServiceBusOptions;

        public ApiKeyMiddleware(RequestDelegate next, 
            ILogger<ApiKeyMiddleware> logger, 
            IMessageBusService messageBusService, 
            IOptions<AzureServiceBusOptions> azureServiceBusOptions)
        {
            _next = next;
            _logger = logger;
            _messageBusService = messageBusService;
            _azureServiceBusOptions = azureServiceBusOptions.Value;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            using var scope = context.RequestServices.CreateScope();
            var mediator = scope.ServiceProvider.GetRequiredService<ISender>();

            var path = context.Request.Path.Value;

            if (path.StartsWith("/api/data/download"))
            {
                var apiKey = context.Request.Headers["X-API-KEY"].FirstOrDefault();

                if (string.IsNullOrWhiteSpace(apiKey))
                {
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    await context.Response.WriteAsync("API key missing");
                    return;
                }

                var dataBrokerKey = await mediator.Send(new ValidateApiKeyQuery(apiKey));

                if (dataBrokerKey == null)
                {
                    context.Response.StatusCode = StatusCodes.Status403Forbidden;
                    await context.Response.WriteAsync("Invalid data broker key");
                    return;
                }

                var query = new DataBrokerSnapshotQuery(dataBrokerKey.DataBrokerId);
                var result = await mediator.Send(query);

                if(result == null)
                {
                    context.Response.StatusCode = StatusCodes.Status403Forbidden;
                    await context.Response.WriteAsync("Invalid data broker key");
                    return;
                } 
                else if(result.PaymentAmount > 0 && result.PaymentDueDate <= DateTime.Now)
                {
                    context.Response.StatusCode = StatusCodes.Status403Forbidden;
                    await context.Response.WriteAsync("Payment Due!!!");
                    return;
                }

                context.Items["DataBrokerId"] = dataBrokerKey.DataBrokerId;
                context.Items["DataBrokerKeyId"] = dataBrokerKey.Id;
            }

            await _next(context);
        }
    }
}
