using CPPA.DROP.Admin.Azure.Functions.Context;
using CPPA.DROP.Admin.Azure.Functions.Models;
using CPPA.DROP.Admin.Azure.Functions.Services.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CPPA.DROP.Admin.Azure.Functions.Services
{
    public class ScheduleNotificationService : IScheduleNotificationService
    {
        private readonly DropDbContext _dbContext;
        private readonly INotificationService _notificationService;
        private readonly ILogger<ScheduleNotificationService> _logger;
        private const string _registrationUrl = "https://cppa.ca.gov/databrokers/register";

        public ScheduleNotificationService(
            DropDbContext dbContext,
            INotificationService notificationService,
            ILogger<ScheduleNotificationService> logger)
        {
            _dbContext = dbContext;
            _notificationService = notificationService;
            _logger = logger;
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