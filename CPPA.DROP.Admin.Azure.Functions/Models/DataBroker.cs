namespace CPPA.DROP.Admin.Azure.Functions.Models
{
    public class DataBroker
    {
        public Guid Id { get; set; }
        public string OrganizationName { get; set; }
        public string? PointOfContactEmailAddress { get; set; }
        public string? PrimaryEmailAddress { get; set; }
        public string? SecondaryEmailAddress { get; set; }
        public Guid FinancialYearId { get; set; }
        public FinancialYear FinancialYear { get; set; }
        public Guid StatusCodeId { get; set; }
    }

    public class DataBrokerStatusIds
    {
        public static readonly Guid Inactive = new Guid("a598d98e-0200-4939-acfb-339b34b7ea35");
        public static readonly Guid PendingApproval = new Guid("d9bad653-4943-4800-ac5e-a984ef8fdf6e");
        public static readonly Guid Suspended = new Guid("a4d82879-e4f1-4dad-b23f-6e8c6aeb57bd");
    }
}
