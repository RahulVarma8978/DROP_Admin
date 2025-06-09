using System.Threading.Tasks;

namespace CPPA.SharedKernel.Interfaces
{
    public interface IPaymentGateway
    {
        Task<string> CreatePaymentAsync(decimal amount, string currency, string description);
        Task<bool> RefundPaymentAsync(string transactionId, decimal amount);
    }
}
