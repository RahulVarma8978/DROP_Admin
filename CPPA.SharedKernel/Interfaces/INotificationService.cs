namespace CPPA.SharedKernel.Interfaces
{
    public interface INotificationService
    {
        Task SendEmailAsync(string to, string subject, string body, bool isHtml = false);
        Task SendSmsAsync(string toPhoneNumber, string message);
    }
}
