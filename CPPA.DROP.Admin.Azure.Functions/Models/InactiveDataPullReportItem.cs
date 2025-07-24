namespace CPPA.DROP.Admin.Azure.Functions.Models
{
    public class InactiveDataPullReportItem
    {
        public string OrganizationName { get; set; } = null!;
        public string LastPullDate { get; set; } = null!;
        public string DaysSinceLastPull { get; set; } = null!;
    }
}
