namespace CPPA.SharedKernel.Requests
{
    public class PhoneVerificationRequest
    {
        public string PhoneNumber { get; set; }
        public string Code { get; set; }
        public string UserId { get; set; }
    }
}