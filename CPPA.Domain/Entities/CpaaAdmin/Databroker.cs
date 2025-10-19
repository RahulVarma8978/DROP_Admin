using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CPPA.Domain.Entities.Base;

namespace CPPA.Domain.Entities.CpaaAdmin
{
    public class DataBroker : EntityBase
    {
        [Key]
        [Column("id")]
        public Guid Id { get; set; }

        public Guid? ParentDatabrokerId { get; set; }

        [Column(TypeName = "varchar(max)")]
        public string? OrganizationName { get; set; }

        [StringLength(256)]
        [Required]
        public string BusinessName { get; set; } = null!;

        [Column(TypeName = "varchar(max)")]
        public string? PrimaryWebSite { get; set; }

        [Column(TypeName = "varchar(max)")]
        public string? Address { get; set; }

        [StringLength(256)]
        public string? PrimaryEmailAddress { get; set; }

        [StringLength(50)]
        public string? PrimaryPhoneNumber { get; set; }

        [StringLength(500)]
        public string? PrimaryAddressComments { get; set; }

        [StringLength(256)]
        public string? PointOfContactLastName { get; set; }

        [StringLength(256)]
        public string? PointOfContactFirstName { get; set; }

        [StringLength(256)]
        public string? PointOfContactMiddleName { get; set; }

        [StringLength(256)]
        public string? PointOfContactEmailAddress { get; set; }

        [StringLength(50)]
        public string? PointOfContactPhoneNumber { get; set; }

        public Guid? FinancialYearId { get; set; }

        [Required]
        public Guid StatusCodeId { get; set; }

        public Guid? LookUpTypeId { get; set; }

        

        public DateTime? RegistrationDate { get; set; }

        [StringLength(9)]
        public string? BusinessEINorTIN { get; set; }

        [StringLength(256)]
        public string? SecondaryFirstName { get; set; }

        [StringLength(256)]
        public string? SecondaryLastName { get; set; }

        [StringLength(256)]
        public string? SecondaryEmailAddress { get; set; }

        [StringLength(50)]
        public string? SecondaryPhoneNumber { get; set; }

        public bool? OperatedAsDataBroker { get; set; }

        public string? AdditionalInformations { get; set; }
        public bool? PaymentMethod { get; set; }
        public string? FNName { get; set; }
        public string? JobTitle { get; set; }
        public DateTime? SignDate { get; set; }


        // Navigation properties
        public virtual ICollection<DataBrokerKey> DataBrokerKeys { get; set; } = new List<DataBrokerKey>();
        public virtual ICollection<DataBrokerQuestionAnswer> DataBrokerQuestionAnswers { get; set; } = new List<DataBrokerQuestionAnswer>();
        public virtual ICollection<DataBrokerUser> DataBrokerUsers { get; set; } = new List<DataBrokerUser>();
        public virtual ICollection<DropRequestExcludedDataBroker> DropRequestExcludedDataBrokers { get; set; } = new List<DropRequestExcludedDataBroker>();
        public virtual ICollection<DatabrokerPayment> DatabrokerPayments { get; set; } = new List<DatabrokerPayment>();

        public virtual ICollection<DatabrokerAdditionalInformation> DatabrokerAdditionalInformations { get; set; } = new List<DatabrokerAdditionalInformation>();
        public virtual ICollection<DataBrokerKeyPreference> DataBrokerKeyPreferences { get; set; } = new List<DataBrokerKeyPreference>();

        [ForeignKey("FinancialYearId")]
        public virtual FinancialYear? FinancialYear { get; set; }

        [ForeignKey("StatusCodeId")]
        public virtual LookUpCode StatusCode { get; set; } = null!;

        [ForeignKey("LookUpTypeId")]
        public virtual LookUpType? LookUpType { get; set; }

        [ForeignKey("ParentDatabrokerId")]
        [InverseProperty("InverseParentDatabroker")]
        public virtual DataBroker? ParentDatabroker { get; set; }

        [InverseProperty("ParentDatabroker")]
        public virtual ICollection<DataBroker> InverseParentDatabroker { get; set; } = new List<DataBroker>();

    }

    public class DataBrokerStatusIds
    {
        public static readonly Guid Active = new Guid("0d892679-8be0-4284-ae0e-a1c3db945694");
        public static readonly Guid Inactive = new Guid("a598d98e-0200-4939-acfb-339b34b7ea35");
        public static readonly Guid PendingApproval = new Guid("d9bad653-4943-4800-ac5e-a984ef8fdf6e");
        public static readonly Guid PendingRegistration = new Guid("943df76d-d5ed-4238-bfa4-f068f0346c26");
        public static readonly Guid PendingPayment = new Guid("b512a2c3-3a95-49ee-90e0-8e89314e4ace");
        public static readonly Guid Suspended = new Guid("a4d82879-e4f1-4dad-b23f-6e8c6aeb57bd");
        public static readonly Guid Registered = new Guid("603bec57-f00e-4204-869d-8a8a17f2c975");
        public static readonly Guid Paid = new Guid("5c39d248-1442-433e-aba2-527f393e2eec");
        public static readonly Guid Approved = new Guid("508aaa20-c5c1-41a0-81eb-bf98ae1b62f0");
    }
}