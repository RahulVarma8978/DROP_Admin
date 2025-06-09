using System.Threading.Tasks;

namespace CPPA.SharedKernel.Interfaces
{
    public interface INotificationService
    {
        Task SendEmailAsync(string to, string subject, string body);
        Task SendSmsAsync(string toPhoneNumber, string message);
    }
}
