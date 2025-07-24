namespace CPPA.SharedKernel.Requests
{
    public class EmailVerificationRequest
    {
        public string Email { get; set; }
        public string Code { get; set; }
        public string UserId { get; set; }
    }
    public class ConfirmationEmailRequest
    {
        public string Email { get; set; }
        public string UserId { get; set; }
        public string Message { get; set; }
    }
}