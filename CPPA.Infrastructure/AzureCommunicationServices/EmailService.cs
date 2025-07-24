using Azure.Communication.Email;
using Azure;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CPPA.Infrastructure.AzureCommunicationServices
{
    public interface IEmailService
    {
        Task SendEmailAsync(string toEmail, string subject, string body);
    }

    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;
        private readonly EmailClient _emailClient;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
            string connectionString = _configuration["AzureCommunicationServices:ConnectionString"];
            _emailClient = _emailClient = new EmailClient(connectionString);
        }

        public async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            var emailRecipients = new EmailRecipients(new[] { new Azure.Communication.Email.EmailAddress(toEmail) });
            var emailMessage = new EmailMessage(
                senderAddress: _configuration["AzureCommunicationServices:SenderEmail"],
                content: new EmailContent(subject)
                {
                    PlainText = body
                },
                recipients: emailRecipients);

            await _emailClient.SendAsync( 
                wait: WaitUntil.Completed,
                message: emailMessage);

        }
    }
}