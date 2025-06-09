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

        [StringLength(500)]
        public string OrganizationName { get; set; } = null!;

        [StringLength(500)]
        public string? BusinessName { get; set; }

        [StringLength(300)]
        public string PrimaryWebSite { get; set; } = null!;

        public string? Address { get; set; }

        [StringLength(200)]
        public string PrimaryEmailAddress { get; set; } = null!;

        [StringLength(50)]
        public string? PrimaryPhoneNumber { get; set; }

        public string PrimaryAddressComments { get; set; } = null!;

        [StringLength(100)]
        public string PointOfContactLastName { get; set; } = null!;

        [StringLength(100)]
        public string PointOfContactFirstName { get; set; } = null!;

        [StringLength(100)]
        public string? PointOfContactMidddleName { get; set; }

        [StringLength(100)]
        public string PointOfContactEmailAddress { get; set; } = null!;

        [StringLength(20)]
        public string PointOfContactPhoneNumber { get; set; } = null!;

        public Guid FinancialYearId { get; set; }

        public Guid StatusCodeId { get; set; }       

        public byte[] RowVersion { get; set; } = null!;

        public virtual ICollection<DataBrokerKey> DataBrokerKeys { get; set; } = new List<DataBrokerKey>();

        public virtual ICollection<DataBrokerQuestionAnswer> DataBrokerQuestionAnswers { get; set; } = new List<DataBrokerQuestionAnswer>();

        public virtual ICollection<DataBrokerUser> DataBrokerUsers { get; set; } = new List<DataBrokerUser>();

        public virtual ICollection<DropRequestExcludedDataBroker> DropRequestExcludedDataBrokers { get; set; } = new List<DropRequestExcludedDataBroker>();

        [ForeignKey("FinancialYearId")]
        public virtual FinancialYear FinancialYear { get; set; } = null!;

        public virtual ICollection<DatabrokerPayment> DatabrokerPayments { get; set; } = new List<DatabrokerPayment>();

        [ForeignKey("StatusCodeId")]
        public virtual LookUpCode StatusCode { get; set; } = null!;

    }
}