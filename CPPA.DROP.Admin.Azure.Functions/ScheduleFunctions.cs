using CPPA.DROP.Admin.Azure.Functions.Services.Interface;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

public class ScheduleFunctions
{
    private readonly ILogger _logger;
    private readonly IScheduleNotificationService _scheduleNotificationService;

    public ScheduleFunctions(ILoggerFactory loggerFactory, IScheduleNotificationService scheduleNotificationService)
    {
        _logger = loggerFactory.CreateLogger<ScheduleFunctions>();
        _scheduleNotificationService = scheduleNotificationService;
    }

    [Function("FifteenDaysFunction")]
    public async Task RunFifteenDayReminderAsync([TimerTrigger("0 * * * * *")] TimerInfo myTimer)
    {
        _logger.LogInformation($"FifteenDaysFunction triggered at {DateTime.UtcNow}");
        await _scheduleNotificationService.SendFifteenDayReminderAsync();
    }

    [Function("OneDayFunction")]
    public async Task RunOneDayReminderAsync([TimerTrigger("0 * * * * *")] TimerInfo myTimer)
    {
        _logger.LogInformation($"OneDayFunction triggered at {DateTime.UtcNow}");
        await _scheduleNotificationService.SendOneDayReminderAsync();
    }

    [Function("LateRegistrationNoticeFunction")]
    public async Task RunLateRegistrationNoticeAsync([TimerTrigger("0 * * * * *")] TimerInfo myTimer)
    {
        _logger.LogInformation($"LateRegistrationNoticeFunction triggered at {DateTime.UtcNow}");
        await _scheduleNotificationService.SendLateRegistrationNoticeAsync();
    }

    [Function("DataPullNonComplianceReportFunction")]
    public async Task RunDataPullNonComplianceReportAsync([TimerTrigger("0 0 0 * * *")] TimerInfo myTimer)
    {
        _logger.LogInformation($"DataPullNonComplianceReportFunction triggered at {DateTime.UtcNow}");
        await _scheduleNotificationService.SendDataPullNonComplianceReportAsync();
    }

    [Function("DataPushNonComplianceReportFunction")]
    public async Task RunDataPushNonComplianceReportAsync([TimerTrigger("0 0 0 * * *")] TimerInfo myTimer)
    {
        _logger.LogInformation($"DataPushNonComplianceReportFunction triggered at {DateTime.UtcNow}");
        await _scheduleNotificationService.SendDataPushNonComplianceReportAsync();
    }
}