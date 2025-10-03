using Azure;
using Azure.Communication.Email;
using CPPA.DROP.Admin.Azure.Functions.Services.Interface;
using Microsoft.Extensions.Configuration;

namespace CPPA.DROP.Admin.Azure.Functions.Services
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

                try
                {

                    var emailMessage = new EmailMessage(_senderEmail, to, emailContent);

                    await _emailClient.SendAsync(WaitUntil.Completed, emailMessage);
                }
                catch(Exception ex)
                {

                }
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

        public async Task SendEmailToMultipleRecipientAsync(IEnumerable<string> toAddresses, string subject, string body, bool isHtml = false)
        {
            var validRecipients = toAddresses?
                .Where(a => !string.IsNullOrWhiteSpace(a))
                .Select(a => a.Trim())
                .Where(a => a.Length > 0)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Select(a => new EmailAddress(a))
                .ToList();

            if (validRecipients == null || validRecipients.Count == 0)
                throw new ArgumentException("No valid recipients provided.", nameof(toAddresses));

            var content = new EmailContent(subject)
            {
                Html = isHtml ? body : null,
                PlainText = isHtml ? null : body
            };

            var recipients = new EmailRecipients(validRecipients);
            var message = new EmailMessage(_senderEmail, recipients, content);

            await _emailClient.SendAsync(WaitUntil.Completed, message);
        }

        public async Task SendEmailWithAttachmentAsync(
             IEnumerable<string> to,
             string subject,
             string htmlBody,
             IEnumerable<EmailAttachment> attachments)
        {
            var content = new EmailContent(subject)
            {
                Html = htmlBody
            };

            await SendEmailMessageAsync(_senderEmail, to, content, attachments);
        }

        private async Task<EmailSendOperation> SendEmailMessageAsync(
            string senderAddress,
            IEnumerable<string> toRecipients,
            EmailContent content,
            IEnumerable<EmailAttachment> attachments)
        {
            var recipients = new EmailRecipients(
                to: toRecipients.Select(addr => new EmailAddress(addr)).ToList());

            var message = new EmailMessage(
                senderAddress: senderAddress,
                recipients: recipients,
                content: content);

            if (attachments != null)
            {
                foreach (var att in attachments)
                {
                    message.Attachments.Add(att);
                }
            }

            try
            {
                return await _emailClient.SendAsync(WaitUntil.Completed, message);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(
                    $"Failed to send email via ACS from '{senderAddress}'.", ex);
            }
        }

        public Task SendSmsAsync(string toPhoneNumber, string message)
        {
            // If needed later: Implement using Azure Communication SMS SDK
            throw new NotImplementedException("SMS sending is not implemented yet.");
        }
    }
}
