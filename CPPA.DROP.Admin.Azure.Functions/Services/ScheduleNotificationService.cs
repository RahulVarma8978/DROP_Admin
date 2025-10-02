using CPPA.DROP.Admin.Azure.Functions.Context;
using CPPA.DROP.Admin.Azure.Functions.Models;
using CPPA.DROP.Admin.Azure.Functions.Services.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace CPPA.DROP.Admin.Azure.Functions.Services
{
    public class ScheduleNotificationService : IScheduleNotificationService
    {
        private readonly DropDbContext _dbContext;
        private readonly INotificationService _notificationService;
        private readonly ILogger<ScheduleNotificationService> _logger;
        private const string _registrationUrl = "https://cppa.ca.gov/databrokers/register";
        private readonly DateTime _globalStartDate;

        public ScheduleNotificationService(
            DropDbContext dbContext,
            INotificationService notificationService,
            IConfiguration config,
            ILogger<ScheduleNotificationService> logger)
        {
            _dbContext = dbContext;
            _notificationService = notificationService;
            _logger = logger;

            if (!DateTime.TryParse(config["GlobalStartDate"], out _globalStartDate))
            {
                throw new ArgumentException(
                    "Invalid or missing GlobalStartDate in configuration.");
            }
        }

        public async Task SendFifteenDayReminderAsync()
        {
            var targetDate = DateTime.UtcNow.Date.AddDays(-15);
            await SendNotificationAsync(targetDate, "15-Day Reminder", (template, broker, year, nextYear) =>
            {
                var subject = template.Subject.Replace("{{NextYear}}", nextYear.ToString());
                var body = ReplaceTokens(template.Body, broker.OrganizationName, year, nextYear);
                return (subject, body);
            });
        }

        public async Task SendOneDayReminderAsync()
        {
            var targetDate = DateTime.UtcNow.Date.AddDays(-1);
            await SendNotificationAsync(targetDate, "One-Day Reminder", (template, broker, year, nextYear) =>
            {
                var subject = template.Subject.Replace("{{NextYear}}", nextYear.ToString());
                var body = ReplaceTokens(template.Body, broker.OrganizationName, year, nextYear);
                return (subject, body);
            });
        }

        public async Task SendLateRegistrationNoticeAsync()
        {
            var targetDate = DateTime.UtcNow.Date.AddDays(1);
            await SendNotificationAsync(targetDate, "Late Registration Notice", (template, broker, year, nextYear) =>
            {
                var subject = template.Subject.Replace("{{OrganizationName}}", broker.OrganizationName);
                var body = ReplaceTokens(template.Body, broker.OrganizationName, year, nextYear);
                return (subject, body);
            });
        }

        public async Task SendDataPullNonComplianceReportAsync()
        {
            var today = DateTime.UtcNow.Date;
            var cutoffDate = today.AddDays(-45);
            var graceEndDate = _globalStartDate.Date.AddDays(45);

            // Active brokers + their last DownloadedAt since global start
            var lastDownloads = await _dbContext.DataBrokers
                .Where(b => b.StatusCodeId != DataBrokerStatusIds.Inactive
                         && b.StatusCodeId != DataBrokerStatusIds.Suspended
                         && b.StatusCodeId != DataBrokerStatusIds.PendingApproval)
                .Select(b => new
                {
                    Broker = b,
                    LastDownload = _dbContext.DataExport
                        .Where(e => e.DataBrokerId == b.Id
                                 && e.DownloadedAt.HasValue
                                 && e.DownloadedAt.Value.Date >= _globalStartDate.Date)
                        .Max(e => (DateTime?)e.DownloadedAt)
                })
                .ToListAsync();

            var nonCompliant = lastDownloads
                .Where(x =>
                    (x.LastDownload.HasValue && x.LastDownload.Value.Date <= cutoffDate) ||
                    (!x.LastDownload.HasValue && today > graceEndDate))
                .ToList();

            if (nonCompliant.Count == 0)
            {
                _logger.LogInformation("DataPull: No non-compliant brokers today.");
                return;
            }

            foreach (var item in nonCompliant)
            {
                var b = item.Broker;
                var recipients = BuildRecipients(b);
                if (recipients.Count == 0)
                {
                    _logger.LogWarning("DataPull: No recipient emails for broker {Org} ({Id}).", b.OrganizationName, b.Id);
                    continue;
                }

                string lastPullDate = item.LastDownload?.ToString("yyyy-MM-dd") ?? "N/A";
                string daysSince = item.LastDownload.HasValue
                    ? (today - item.LastDownload.Value.Date).Days.ToString()
                    : (today - _globalStartDate.Date).Days.ToString();

                string subject = "Data Pull Compliance Notice";
                string body = $@"
                    <html>
                      <body style='font-family: Arial, sans-serif; font-size:14px; color:#333;'>
                        <p>Hello <strong>{b.OrganizationName}</strong>,</p>
                        <p>Our records show that you are <span style='color:red; font-weight:bold;'>not compliant</span> with Data Pull requirements.</p>
                        <table style='border-collapse: collapse; margin-top:10px;'>
                          <tr><td style='border:1px solid #ddd; padding:8px; font-weight:bold;'>Last Pull Date</td><td style='border:1px solid #ddd; padding:8px;'>{lastPullDate}</td></tr>
                          <tr><td style='border:1px solid #ddd; padding:8px; font-weight:bold;'>Days Since Last Pull</td><td style='border:1px solid #ddd; padding:8px;'>{daysSince}</td></tr>
                        </table>
                        <p style='margin-top:15px;'>Please ensure compliance at the earliest.</p>
                        <p>Thank you,<br/>Compliance Team</p>
                      </body>
                    </html>";

                try
                {
                    await _notificationService.SendEmailToMultipleRecipientAsync(recipients, subject, body, isHtml: true);
                    _logger.LogInformation("DataPull: Email sent to {Org}.", b.OrganizationName);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "DataPull: Failed to send email to {Org}.", b.OrganizationName);
                }
            }
        }

        public async Task SendDataPushNonComplianceReportAsync()
        {
            var today = DateTime.UtcNow.Date;
            var cutoffDate = today.AddDays(-45);

            // Active brokers + their latest export with DownloadedAt
            var latestExports = await _dbContext.DataBrokers
                .Where(b => b.StatusCodeId != DataBrokerStatusIds.Inactive
                         && b.StatusCodeId != DataBrokerStatusIds.Suspended
                         && b.StatusCodeId != DataBrokerStatusIds.PendingApproval)
                .Select(b => new
                {
                    Broker = b,
                    LatestExport = _dbContext.DataExport
                        .Where(e => e.DataBrokerId == b.Id && e.DownloadedAt.HasValue)
                        .OrderByDescending(e => e.DownloadedAt)
                        .FirstOrDefault()
                })
                .ToListAsync();

            var candidates = latestExports.Where(x => x.LatestExport != null).ToList();
            if (candidates.Count == 0)
            {
                _logger.LogInformation("DataPush: No brokers have pulled data; nothing to check.");
                return;
            }

            foreach (var item in candidates)
            {
                var b = item.Broker;
                var e = item.LatestExport!;
                var lastPullDate = e.DownloadedAt!.Value.Date;

                // Strict AND: last pull older than cutoff AND exported != sum(updated) for same run
                if (lastPullDate > cutoffDate) continue;

                var totalUpdated = await _dbContext.DataUpload
                    .Where(u => u.DataBrokerId == b.Id && u.RunId == e.RunId)
                    .SumAsync(u => (int?)u.UpdatedRecordCount) ?? 0;

                if (e.ExportedRecordCount == totalUpdated) continue; // compliant

                var recipients = BuildRecipients(b);
                if (recipients.Count == 0)
                {
                    _logger.LogWarning("DataPush: No recipient emails for broker {Org} ({Id}).", b.OrganizationName, b.Id);
                    continue;
                }

                string subject = "Data Push Compliance Notice";
                string body = $@"
                    <html>
                      <body style='font-family: Arial, sans-serif; font-size:14px; color:#333;'>
                        <p>Hello <strong>{b.OrganizationName}</strong>,</p>
                        <p>Our records show that you are <span style='color:red; font-weight:bold;'>not compliant</span> with Data Push requirements.</p>
                        <table style='border-collapse: collapse; margin-top:10px;'>
                          <tr><td style='border:1px solid #ddd; padding:8px; font-weight:bold;'>Last Pull Date</td><td style='border:1px solid #ddd; padding:8px;'>{lastPullDate:yyyy-MM-dd}</td></tr>
                          <tr><td style='border:1px solid #ddd; padding:8px; font-weight:bold;'>Records Exported</td><td style='border:1px solid #ddd; padding:8px;'>{e.ExportedRecordCount}</td></tr>
                          <tr><td style='border:1px solid #ddd; padding:8px; font-weight:bold;'>Records Uploaded</td><td style='border:1px solid #ddd; padding:8px;'>{totalUpdated}</td></tr>
                        </table>
                        <p style='margin-top:15px;'>Please ensure compliance at the earliest.</p>
                        <p>Thank you,<br/>Compliance Team</p>
                      </body>
                    </html>";

                try
                {
                    await _notificationService.SendEmailToMultipleRecipientAsync(recipients, subject, body, isHtml: true);
                    _logger.LogInformation("DataPush: Email sent to {Org}.", b.OrganizationName);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "DataPush: Failed to send email to {Org}.", b.OrganizationName);
                }
            }
        }

        private async Task SendNotificationAsync(DateTime targetDate, string templateName,
            Func<CommunicationTemplate, DataBroker, int, int, (string subject, string body)> formatMessage)
        {
            var financialYears = await _dbContext.FinancialYear
                .Include(fy => fy.DataBrokers)
                .Where(fy => fy.EndDate.Date == targetDate)
                .ToListAsync();

            var template = await _dbContext.CommunicationTemplates
                .FirstOrDefaultAsync(t => t.TemplateName == templateName);

            if (template == null)
            {
                _logger.LogWarning($"No template found with name '{templateName}'.");
                return;
            }

            foreach (var fy in financialYears)
            {
                var year = fy.Year;
                var nextYear = year + 1;

                foreach (var broker in fy.DataBrokers)
                {
                    var (subject, body) = formatMessage(template, broker, year, nextYear);
                    await _notificationService.SendEmailAsync(broker.PointOfContactEmailAddress, subject, body, true);
                    _logger.LogInformation($"Email sent to: {broker.PointOfContactEmailAddress}");
                }
            }
        }

        private string ReplaceTokens(string template, string orgName, int year, int nextYear)
        {
            return template
                .Replace("{{OrganizationName}}", orgName)
                .Replace("{{Year}}", year.ToString())
                .Replace("{{NextYear}}", nextYear.ToString())
                .Replace("{{RegistrationLink}}", _registrationUrl);
        }

        private static List<string> BuildRecipients(DataBroker b) =>
            new[]
            {
                b.PrimaryEmailAddress,
                b.PointOfContactEmailAddress,
                b.SecondaryEmailAddress
            }
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Select(x => x!.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
    }
}