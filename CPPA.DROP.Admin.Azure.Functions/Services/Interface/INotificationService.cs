using Azure.Communication.Email;

namespace CPPA.DROP.Admin.Azure.Functions.Services.Interface
{
    public interface INotificationService
    {
        Task SendEmailAsync(string to, string subject, string body, bool isHtml = false);
        Task SendEmailToMultipleRecipientAsync(IEnumerable<string> toAddresses, string subject, string body, bool isHtml = false);
        Task SendSmsAsync(string toPhoneNumber, string message);
        Task SendEmailWithAttachmentAsync(
            IEnumerable<string> to,
            string subject,
            string htmlBody,
            IEnumerable<EmailAttachment> attachments);
    }
}
