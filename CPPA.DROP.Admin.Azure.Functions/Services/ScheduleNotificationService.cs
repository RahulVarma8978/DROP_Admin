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
            var cutoffDate = DateTime.UtcNow.Date.AddDays(-45);
            var graceEndDate = _globalStartDate.AddDays(45);

            // Get brokers and their last download
            var lastDownloads = await _dbContext.DataBrokers
                .Where(b => b.StatusCodeId != DataBrokerStatusIds.Inactive
                         && b.StatusCodeId != DataBrokerStatusIds.Suspended
                         && b.StatusCodeId != DataBrokerStatusIds.PendingApproval)
                .Select(b => new
                {
                    b.Id,
                    b.OrganizationName,
                    b.PrimaryEmailAddress,
                    LastDownload = _dbContext.DataExport
                        .Where(e => e.DataBrokerId == b.Id
                                 && e.DownloadedAt.HasValue
                                 && e.DownloadedAt.Value.Date >= _globalStartDate)
                        .Max(e => (DateTime?)e.DownloadedAt)
                })
                .ToListAsync();

            // Non-compliance rules:
            // - Download exists but older than 45 days
            // - No download at all AND today > (global start + 45 days)
            var nonCompliant = lastDownloads
                .Where(x =>
                    (x.LastDownload.HasValue && x.LastDownload.Value.Date <= cutoffDate) ||
                    (!x.LastDownload.HasValue && DateTime.UtcNow.Date > graceEndDate))
                .ToList();

            if (!nonCompliant.Any())
            {
                _logger.LogInformation("No inactive data pulls found today.");
                return;
            }

            foreach (var broker in nonCompliant)
            {
                string lastPullDate = broker.LastDownload?.ToString("yyyy-MM-dd") ?? "N/A";
                string daysSince = broker.LastDownload.HasValue
                    ? (DateTime.UtcNow.Date - broker.LastDownload.Value.Date).Days.ToString()
                    : (DateTime.UtcNow.Date - _globalStartDate).Days.ToString();

                string subject = "Data Pull Compliance Notice";

                string body = $@"
                    <html>
                      <body style='font-family: Arial, sans-serif; font-size:14px; color:#333;'>
                        <p>Hello <strong>{broker.OrganizationName}</strong>,</p>

                        <p>Our records show that you are 
                           <span style='color:red; font-weight:bold;'>not compliant</span> 
                           with Data Pull requirements.</p>

                        <table style='border-collapse: collapse; margin-top:10px;'>
                          <tr>
                            <td style='border:1px solid #ddd; padding:8px; font-weight:bold;'>Last Pull Date</td>
                            <td style='border:1px solid #ddd; padding:8px;'>{lastPullDate}</td>
                          </tr>
                          <tr>
                            <td style='border:1px solid #ddd; padding:8px; font-weight:bold;'>Days Since Last Pull</td>
                            <td style='border:1px solid #ddd; padding:8px;'>{daysSince}</td>
                          </tr>
                        </table>

                        <p style='margin-top:15px;'>
                          Please ensure compliance at the earliest.
                        </p>

                        <p>Thank you,<br/>Compliance Team</p>
                      </body>
                    </html>";

                if (!string.IsNullOrWhiteSpace(broker.PrimaryEmailAddress))
                {
                    try
                    {
                        await _notificationService.SendEmailAsync(
                            broker.PrimaryEmailAddress,
                            subject,
                            body,
                            isHtml: true
                        );

                        _logger.LogInformation($"Compliance email sent to {broker.OrganizationName} ({broker.PrimaryEmailAddress}).");
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, $"Failed to send compliance email to {broker.OrganizationName} ({broker.PrimaryEmailAddress}).");
                    }
                }
                else
                {
                    _logger.LogWarning($"DataBroker {broker.OrganizationName} does not have a PrimaryEmailAddress.");
                }
            }
        }

        public async Task SendDataPushNonComplianceReportAsync()
        {
            var cutoffDate = DateTime.UtcNow.Date.AddDays(-45);

            // Step 1: Get each broker with their latest export (DownloadedAt != null)
            var brokerLatestExports = await _dbContext.DataBrokers
                .Where(b => b.StatusCodeId != DataBrokerStatusIds.Inactive
                         && b.StatusCodeId != DataBrokerStatusIds.Suspended
                         && b.StatusCodeId != DataBrokerStatusIds.PendingApproval)
                .Select(b => new
                {
                    b.Id,
                    b.OrganizationName,
                    b.PrimaryEmailAddress,
                    LatestExport = _dbContext.DataExport
                        .Where(e => e.DataBrokerId == b.Id && e.DownloadedAt.HasValue)
                        .OrderByDescending(e => e.DownloadedAt)
                        .FirstOrDefault()
                })
                .ToListAsync();

            var nonCompliant = new List<(string Org, string Email, DateTime LastPull, int Exported, int Uploaded)>();

            foreach (var broker in brokerLatestExports)
            {
                var latestExport = broker.LatestExport;
                if (latestExport == null)
                {
                    // Never pulled → push compliance doesn't apply until they pull
                    continue;
                }

                var lastPullDate = latestExport.DownloadedAt!.Value.Date;
                var exportedCount = latestExport.ExportedRecordCount;

                // Step 2: Get uploads for this broker/run
                var uploads = await _dbContext.DataUpload
                    .Where(u => u.DataBrokerId == broker.Id && u.RunId == latestExport.RunId)
                    .ToListAsync();

                var totalUpdated = uploads.Sum(u => u.UpdatedRecordCount);

                // Step 3: Apply strict AND rule
                if (lastPullDate <= cutoffDate && exportedCount != totalUpdated)
                {
                    nonCompliant.Add((broker.OrganizationName,
                                      broker.PrimaryEmailAddress,
                                      lastPullDate,
                                      exportedCount,
                                      totalUpdated));
                }
            }

            if (!nonCompliant.Any())
            {
                _logger.LogInformation("No DataPush non-compliance found today.");
                return;
            }

            // Step 4: Send emails
            foreach (var broker in nonCompliant)
            {
                string subject = "Data Push Compliance Notice";

                string body = $@"
                    <html>
                      <body style='font-family: Arial, sans-serif; font-size:14px; color:#333;'>
                        <p>Hello <strong>{broker.Org}</strong>,</p>

                        <p>Our records show that you are 
                           <span style='color:red; font-weight:bold;'>not compliant</span> 
                           with Data Push requirements.</p>

                        <table style='border-collapse: collapse; margin-top:10px;'>
                          <tr>
                            <td style='border:1px solid #ddd; padding:8px; font-weight:bold;'>Last Pull Date</td>
                            <td style='border:1px solid #ddd; padding:8px;'>{broker.LastPull:yyyy-MM-dd}</td>
                          </tr>
                          <tr>
                            <td style='border:1px solid #ddd; padding:8px; font-weight:bold;'>Records Exported</td>
                            <td style='border:1px solid #ddd; padding:8px;'>{broker.Exported}</td>
                          </tr>
                          <tr>
                            <td style='border:1px solid #ddd; padding:8px; font-weight:bold;'>Records Uploaded</td>
                            <td style='border:1px solid #ddd; padding:8px;'>{broker.Uploaded}</td>
                          </tr>
                        </table>

                        <p style='margin-top:15px;'>
                          Please ensure compliance at the earliest.
                        </p>

                        <p>Thank you,<br/>Compliance Team</p>
                      </body>
                    </html>";

                if (!string.IsNullOrWhiteSpace(broker.Email))
                {
                    try
                    {
                        await _notificationService.SendEmailAsync(
                            broker.Email,
                            subject,
                            body,
                            isHtml: true
                        );

                        _logger.LogInformation($"Push compliance email sent to {broker.Org} ({broker.Email}).");
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, $"Failed to send push compliance email to {broker.Org} ({broker.Email}).");
                    }
                }
                else
                {
                    _logger.LogWarning($"DataBroker {broker.Org} does not have a PrimaryEmailAddress.");
                }
            }
        }


        //private async Task SendNotificationWithAttachmentAsync(byte[] csvBytes, string templateName)
        //{
        //    var template = await _dbContext.CommunicationTemplates
        //        .FirstOrDefaultAsync(t => t.TemplateName == templateName);

        //    var recipients = await _dbContext.CppaUsers
        //        .Where(u => u.StatusCodeId == CppaUserStatusIds.Active && u.RoleName == "Admin"
        //        //&& u.Email=="indukuriravi06@gmail.com"
        //        )
        //        .Select(u => u.Email)
        //        .ToListAsync();

        //    var htmlBody = template.Body;

        //    var attachment = new EmailAttachment(
        //        name: $"DataPullNonCompliantDataBrokers_{DateTime.UtcNow:yyyyMMdd}.csv",
        //        contentType: "text/csv",
        //        content: BinaryData.FromBytes(csvBytes));

        //    await _notificationService.SendEmailWithAttachmentAsync(
        //        to: recipients,
        //        subject: template.Subject,
        //        htmlBody: htmlBody,
        //        attachments: new[] { attachment });

        //    _logger.LogInformation("Report email sent successfully.");
        //}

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
    }
}