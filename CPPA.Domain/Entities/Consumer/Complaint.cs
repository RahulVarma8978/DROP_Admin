using CPPA.Domain.Entities.Base;
using CPPA.Domain.Entities.CpaaAdmin;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Security.Principal;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CPPA.Domain.Entities.Consumer
{
    public class Complaint : EntityBase
    {
        [Key]
        public Guid Id { get; set; }

        public Guid? ConsumerGuId { get; set; }

        public Guid? DatabrokerId { get; set; }

        public Guid? CPPAStaffId { get; set; }

        [StringLength(100)]
        public string? ContactFirstName { get; set; }

        [StringLength(100)]
        public string? ContactLastName { get; set; }

        [StringLength(100)]
        public string? ContactMiddleName { get; set; }

        [StringLength(20)]
        public string? ContactSuffix { get; set; }

        [StringLength(100)]
        public string? ContactPhoneNumber { get; set; }

        [StringLength(200)]
        public string? ContactEmail { get; set; }

        public Guid? ContactReasonId { get; set; }

        public string? AdditionalInformation { get; set; }

        [Required]
        public Guid StatusId { get; set; }

        [StringLength(500)]
        public string? ZendeskTicketID { get; set; }

        [StringLength(50)]
        public string? Category { get; set; }

        [ForeignKey("ContactReasonId")]
        public LookUpCode? ContactReasonLookup { get; set; }

        [ForeignKey("StatusId")]
        public Status Status { get; set; } = null!;

    }

    public class ComplaintStatusIds
    {
        public static readonly Guid PendingApproval = new Guid("27926C73-5C8E-44F4-9086-3E8C22BA10C7");
        public static readonly Guid Rejected = new Guid("EB610E87-4C4C-4303-ADD7-37C094493EAF");
        public static readonly Guid Approved = new Guid("F0D078A6-4D86-496D-A8F7-AFC6F5BB7E58");
    }
    public class ComplaintReasonIds 
    {
        public static readonly Guid Issueswithidentityverification = new Guid("37D17749-A61B-42CC-85DA-A2ABA96812A8");
        public static readonly Guid Requestreviewofresidencydetermination = new Guid("13267D48-B70D-4DC4-A60B-B7E89C1B9D9B");
        public static readonly Guid Databrokerdidnotdeletemydata = new Guid("A2EA7BEB-DC90-4A5B-BDA3-AF74C522DC30");
        public static readonly Guid Issueswithrequest = new Guid("D7973034-EF7D-488C-8F40-54E12826B28A");
        public static readonly Guid Issueswithmydataprofile = new Guid("14FC584E-814D-4438-A31D-64344A8E0180");
        public static readonly Guid Feedbackandsuggestions = new Guid("77E4000A-F42B-47C6-8C53-24142414CEEB");
        public static readonly Guid Other = new Guid("03348EC4-36FF-4B1A-8F37-0041680B93E5");
    }
}
