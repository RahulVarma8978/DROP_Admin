using CPPA.SharedKernel.Interfaces;
using Azure.Communication.Email;
using Microsoft.Extensions.Configuration;
using System.Threading.Tasks;
using Azure;
using System.Net.Mail;

namespace CPPA.Infrastructure.Notifications
{
    public class AzureNotificationService : INotificationService
    {
        private readonly EmailClient _emailClient;
        private readonly string _senderEmail;

        public AzureNotificationService(IConfiguration configuration)
        {
            var connectionString = configuration["AzureCommunicationServices:ConnectionString"];
            _senderEmail = configuration["AzureCommunicationServices:SenderEmail"];

            _emailClient = new EmailClient(connectionString);
        }

        public async Task SendEmailAsync(string to, string subject, string body, bool isHtml = false)
        {
            if (isHtml)
            {
                var emailContent = new EmailContent(subject)
                {
                    Html = body
                };

                var emailMessage = new EmailMessage(_senderEmail, to, emailContent);

                await _emailClient.SendAsync(WaitUntil.Completed, emailMessage);
            }
            else
            {
                var emailContent = new EmailContent(subject)
                {
                    PlainText = body
                };

                var emailMessage = new EmailMessage(_senderEmail, to, emailContent);

                await _emailClient.SendAsync(WaitUntil.Completed, emailMessage);
            }
        }


        public Task SendSmsAsync(string toPhoneNumber, string message)
        {
            // If needed later: Implement using Azure Communication SMS SDK
            throw new NotImplementedException("SMS sending is not implemented yet.");
        }
    }
}
