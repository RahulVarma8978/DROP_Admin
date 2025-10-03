namespace CPPA.DROP.Admin.Azure.Functions.Services.Interface
{
    public interface IScheduleNotificationService
    {
        Task SendFifteenDayReminderAsync();
        Task SendOneDayReminderAsync();
        Task SendLateRegistrationNoticeAsync();
        Task SendDataPullNonComplianceReportAsync();
        Task SendDataPushNonComplianceReportAsync();
    }
}
