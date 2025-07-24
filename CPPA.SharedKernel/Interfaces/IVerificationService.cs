namespace CPPA.SharedKernel.Interfaces
{
    public interface IVerificationService
    {
        Task InitiateVerificationAsync(string userId, string contact, string channel);
        Task<bool> VerifyCodeAsync(string userId, string contact, string code, string channel);
        Task ResendVerificationAsync(string userId, string contact, string channel);
        Task SendConfirmationEmailAsync(string userId, string email, string message);
    }
}