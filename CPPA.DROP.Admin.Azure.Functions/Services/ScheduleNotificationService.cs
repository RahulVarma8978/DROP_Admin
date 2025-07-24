using Azure.Communication.Email;
using CPPA.DROP.Admin.Azure.Functions.Context;
using CPPA.DROP.Admin.Azure.Functions.Models;
using CPPA.DROP.Admin.Azure.Functions.Services.Interface;
using CsvHelper;
using CsvHelper.Configuration;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Text;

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

            var lastDownloads =  await _dbContext.DataBrokers
                .Where(b => b.StatusCodeId != DataBrokerStatusIds.Inactive
                    && b.StatusCodeId != DataBrokerStatusIds.Suspended
                    && b.StatusCodeId != DataBrokerStatusIds.PendingApproval)
                .Select(b => new
                {
                    b.OrganizationName,
                    LastDownload = _dbContext.DataDownload
                    .Where(d => d.DataBrokerKey.DataBrokerId == b.Id 
                        && d.DownloadAt.HasValue 
                        && d.DownloadAt.Value.Date >= _globalStartDate)
                    .Max(d => (DateTime?)d.DownloadAt)
                })
                .ToListAsync();

            var reportRows = lastDownloads
            .Where(x =>
                (x.LastDownload.HasValue &&                  
                x.LastDownload.Value.Date <= cutoffDate) || (!x.LastDownload.HasValue && DateTime.UtcNow.Date > graceEndDate)
                )
            .Select(x => new InactiveDataPullReportItem
                {
                OrganizationName = x.OrganizationName,
                LastPullDate = x.LastDownload?.ToString("yyyy-MM-dd") ?? "N/A",
                DaysSinceLastPull = x.LastDownload.HasValue
                    ? (DateTime.UtcNow.Date - x.LastDownload.Value.Date).Days.ToString()
                    : (DateTime.UtcNow.Date - _globalStartDate).Days.ToString()
                })
                .ToList();

            if (!reportRows.Any())
            {
                _logger.LogInformation("No inactive data pulls found today.");
                return;
            }

            byte[] csvBytes;
            using (var ms = new MemoryStream())
            using (var writer = new StreamWriter(ms, Encoding.UTF8, leaveOpen: true))
            using (var csv = new CsvWriter(writer, new CsvConfiguration(System.Globalization.CultureInfo.InvariantCulture)))
            {
                csv.WriteHeader<InactiveDataPullReportItem>();
                csv.NextRecord();

                csv.WriteRecords(reportRows);
                writer.Flush();
                ms.Position = 0;
                csvBytes = ms.ToArray();
            }

            await SendNotificationWithAttachmentAsync(csvBytes, "Data Pull Compliance Notice");
        }

        private async Task SendNotificationWithAttachmentAsync(byte[] csvBytes, string templateName)
        {
            var template = await _dbContext.CommunicationTemplates
                .FirstOrDefaultAsync(t => t.TemplateName == templateName);

            var recipients = await _dbContext.CppaUsers
                .Where(u => u.StatusCodeId == CppaUserStatusIds.Active && u.RoleName == "Admin"
                //&& u.Email=="indukuriravi06@gmail.com"
                )
                .Select(u => u.Email)
                .ToListAsync();

            var htmlBody = template.Body;

            var attachment = new EmailAttachment(
                name: $"DataPullNonCompliantDataBrokers_{DateTime.UtcNow:yyyyMMdd}.csv",
                contentType: "text/csv",
                content: BinaryData.FromBytes(csvBytes));

            await _notificationService.SendEmailWithAttachmentAsync(
                to: recipients,
                subject: template.Subject,
                htmlBody: htmlBody,
                attachments: new[] { attachment });

            _logger.LogInformation("Report email sent successfully.");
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
    }
}