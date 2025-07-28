using Azure;
using Azure.Communication.Email;
using CPPA.Application.Common.CQRS;
using CPPA.Application.Common.CQRS.DataDownload;
using CPPA.Domain.Entities.CpaaAdmin;
using CPPA.SharedKernel.DTOs.DataBrokers;
using MediatR;
using System.Threading.Channels;

namespace CPPA.Infrastructure.DataExport
{
    public class DataExportBackgroundService : BackgroundService
    {
        private readonly Channel<DataExportWorkItem> _channel;
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<DataExportBackgroundService> _logger;
        private readonly EmailClient _emailClient;
        private readonly string _senderEmail;
        private readonly int _maxParallelism;

        public DataExportBackgroundService(Channel<DataExportWorkItem> channel, IServiceProvider serviceProvider, ILogger<DataExportBackgroundService> logger, IConfiguration configuration)
        {
            _channel = channel;
            _serviceProvider = serviceProvider;
            _logger = logger;
            var connectionString = configuration["AzureCommunicationServices:ConnectionString"];
            _senderEmail = configuration["AzureCommunicationServices:SenderEmail"];
            _maxParallelism = int.Parse(configuration["MaxConcurrentDataPulls"]);
            _emailClient = new EmailClient(connectionString);
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var parallelOptions = new ParallelOptions
            {
                MaxDegreeOfParallelism = _maxParallelism,
                CancellationToken = stoppingToken
            };

            await Parallel.ForEachAsync(
                _channel.Reader.ReadAllAsync(stoppingToken),
                parallelOptions,
                async (workItem, ct) =>
                {
                    using var scope = _serviceProvider.CreateScope();
                    var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

                    try
                    {
                        var query = new GetEntityByIdQuery<DataBroker, DataBrokerDto>(workItem.DataBrokerId);
                        var dataBrokerDto = await mediator.Send(query, stoppingToken);

                        var command = new NewRequestsForDatabrokerCommand(workItem.DataBrokerId, workItem.DataBrokerKeyId);
                        await mediator.Send(command, stoppingToken);

                        var uploadCommand = new UploadJsonAndCsvToAdlsCommand(workItem.DataBrokerKeyId, workItem.DataBrokerId);
                        await mediator.Send(uploadCommand, stoppingToken);

                        await SendEmailAsync(dataBrokerDto.PrimaryEmailAddress, "Data Export Successful", "Your requested data has been exported successfully. You can download now.");

                        _logger.LogInformation("Data export succeeded for DataBrokerId={DataBrokerId}", workItem.DataBrokerId);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error while exporting data for DataBrokerId={DataBrokerId}", workItem.DataBrokerId);

                        try
                        {
                            var query = new GetEntityByIdQuery<DataBroker, DataBrokerDto>(workItem.DataBrokerId);
                            var dataBrokerDto = await mediator.Send(query, stoppingToken);

                            await SendEmailAsync(dataBrokerDto.PrimaryEmailAddress,
                                                 "Data Export Failed",
                                                 "Your data export request has failed. Please try again.");
                            _logger.LogInformation("Failure notification sent to DataBrokerId={DataBrokerId}", workItem.DataBrokerId);
                        }
                        catch (Exception mailEx)
                        {
                            _logger.LogError(mailEx, "Failed to send failure notification for DataBrokerId={DataBrokerId}", workItem.DataBrokerId);
                        }
                    }
                }
            );
        }

        private async Task SendEmailAsync(string to, string subject, string body, bool isHtml = false)
        {
            var content = new EmailContent(subject);
            if (isHtml)
                content.Html = body;
            else
                content.PlainText = body;

            var message = new EmailMessage(_senderEmail, to, content);
            await _emailClient.SendAsync(WaitUntil.Completed, message);
        }
    }
}
