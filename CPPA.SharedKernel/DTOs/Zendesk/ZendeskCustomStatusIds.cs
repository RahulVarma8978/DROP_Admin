namespace CPPA.SharedKernel.DTOs.Zendesk
{
    public static class ZendeskCustomStatusIds
    {
        public const long AppealRejected = 41467017872539;
        public const long AppealApproved = 41467015626139;
    }

    public enum ZendeskAppealStatus
    {
        AppealRejected = 0,
        AppealApproved = 1
    }
}