using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CPPA.SharedKernel.DTOs.DataBrokers
{
    public class DataBrokerReadDto
    {
        public Guid Id { get; set; }

        public Guid? ParentDatabrokerId { get; set; }

        public string? OrganizationName { get; set; }

        [StringLength(256)]
        [Required]
        public string BusinessName { get; set; } = null!;

        public string? PrimaryWebSite { get; set; }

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

        public Guid FinancialYearId { get; set; }

        [Required]
        public Guid StatusCodeId { get; set; }

        public Guid? LookUpTypeId { get; set; }
        public FinancialYearDto FinancialYear { get; set; } = null!;
        public LookUpCodeDto StatusCode { get; set; } = null!;
        public LookUpTypeDto LookUpType { get; set; } = null!;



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

        public string CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }

        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public byte[] RowVersion { get; set; }

        public Guid? StateCodeId { get; set; }
        public Guid? CountryCodeId { get; set; }
        public string? Street { get; set; }
        public string? State { get; set; }
        public string? City { get; set; }
        public string? ZipCode { get; set; }
        public string? Country { get; set; }
        public StateCodeDto? StateCode { get; set; }
        public CountryCodeDto? CountryCode { get; set; }
        public DataBrokerReadDto? ParentDatabroker { get; set; }
        //public List<DataBrokerReadDto> ChildDataBrokers { get; set; } = new List<DataBrokerReadDto>();
        //public List<DataBrokerUserDto> DataBrokerUsers { get; set; } = new List<DataBrokerUserDto>();
        public List<DataBrokerKeyDto> DataBrokerKeys { get; set; } = new List<DataBrokerKeyDto>();
        //public List<DataBrokerPaymentDetailDto> DataBrokerPaymentDetails { get; set; } = new List<DataBrokerPaymentDetailDto>();
        //public List<DataBrokerPaymentMethodDetailDto> DataBrokerPaymentMethodDetails { get; set; } = new List<DataBrokerPaymentMethodDetailDto>();
        //public List<DropRequestExcludedDataBrokerDto> DropRequestExcludedDataBrokers { get; set; } = new List<DropRequestExcludedDataBrokerDto>();
        //public List<DropRequestStatusDto> DropRequestStatuses { get; set; } = new List<DropRequestStatusDto>();

        // Navigation properties

        public string? AdditionalInformations { get; set; }
        public bool? PaymentMethod { get; set; }
        public string? FNName { get; set; }
        public string? JobTitle { get; set; }
        public DateTime? SignDate { get; set; }

    }

    // Other DTOs remain unchanged
    public class StateCodeDto
    {
        public Guid StateID { get; set; }
        [Required, MaxLength(100)]
        public string StateName { get; set; } = null!;
        [Required, MaxLength(2)]
        public string StateAbbreviation { get; set; } = null!;
    }

    public class CountryCodeDto
    {
        public Guid CountryId { get; set; }
        [Required, MaxLength(100)]
        public string CountryDescription { get; set; } = null!;
        [Required, MaxLength(3)]
        public string CountryAbbreviation { get; set; } = null!;
    }

    //public class DataBrokerUserDto
    //{
    //    public Guid Id { get; set; }
    //    public Guid DatabrokerId { get; set; }
    //    [Required, MaxLength(50)]
    //    public string OrganizationEinTin { get; set; } = null!;
    //    [Required, MaxLength(100)]
    //    public string LoginEmail { get; set; } = null!;
    //    [MaxLength(100)]
    //    public string? Password { get; set; }
    //    [Required, MaxLength(200)]
    //    public string AddedBy { get; set; } = null!;
    //    public DateTime AddedAt { get; set; }
    //    [MaxLength(200)]
    //    public string? UpdatedBy { get; set; }
    //    public DateTime? UpdatedAt { get; set; }
    //    public byte[] RowVersion { get; set; } = null!;
    //    public DataBrokerReadDto? DataBroker { get; set; } // Added navigation property to DataBroker
    //}

    //public class DataBrokerKeyDto
    //{
    //    public Guid Id { get; set; }
    //    public Guid DatabrokerId { get; set; }
    //    [Required, MaxLength(100)]
    //    public string BrokerKey { get; set; } = null!;
    //    public Guid DataPreferenceId { get; set; }
    //    public DateTime BrokerKeyActiveDate { get; set; }
    //    public DateTime? BrokerKeyInActiveDate { get; set; }
    //    [Required, MaxLength(200)]
    //    public string AddedBy { get; set; } = null!;
    //    public DateTime AddedAt { get; set; }
    //    [MaxLength(200)]
    //    public string? UpdatedBy { get; set; }
    //    public DateTime? UpdatedAt { get; set; }
    //    public byte[] RowVersion { get; set; } = null!;
    //    public DataPreferenceDto? DataPreference { get; set; }
    //}

    public class DataPreferenceDto
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
    }

   

    public class DataBrokerPaymentStatusCodeDto
    {
        public Guid Id { get; set; }
        public int StatusCodeId { get; set; }
        [MaxLength(500)]
        public string? Description { get; set; }
    }

    public class DataBrokerPaymentMethodDetailDto
    {
        public Guid Id { get; set; }
        public Guid DataBrokerId { get; set; }
        [Required, MaxLength(100)]
        public string PaymentMethod { get; set; } = null!;
        [MaxLength(1)]
        public string? AutoPay { get; set; }
        [MaxLength(200)]
        public string? BankName { get; set; }
        [MaxLength(200)]
        public string? BankAccountName { get; set; }
        [MaxLength(50)]
        public string? AccountNumber { get; set; }
        [MaxLength(50)]
        public string? RoutingNumber { get; set; }
        [MaxLength(100)]
        public string? CardType { get; set; }
        [MaxLength(100)]
        public string? CardNumber { get; set; }
        [MaxLength(300)]
        public string? NameOnCard { get; set; }
        public DateOnly? ExpirationDate { get; set; }
        [Required, MaxLength(200)]
        public string AddedBy { get; set; } = null!;
        public DateTime AddedAt { get; set; }
        [MaxLength(200)]
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public byte[] RowVersion { get; set; } = null!;
    }

    public class DropRequestExcludedDataBrokerDto
    {
        public Guid Id { get; set; }
        [Required]
        public Guid RequestId { get; set; }
        [Required]
        public Guid DataBrokerId { get; set; }

        [Required, MaxLength(200)]
        public string CreatedBy { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        [MaxLength(200)]
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    //public class DropRequestStatusDto
    //{
    //    public Guid Id { get; set; }
    //    public Guid RequestId { get; set; }
    //    public Guid DataBrokerId { get; set; }
    //    public Guid StatusCodeId { get; set; }
    //    public string? DatabrokerComments { get; set; }
    //    [Required, MaxLength(200)]
    //    public string AddedBy { get; set; } = null!;
    //    public DateTime AddedAt { get; set; }
    //    [MaxLength(200)]
    //    public string? UpdatedBy { get; set; }
    //    public DateTime? UpdatedAt { get; set; }
    //    public byte[] RowVersion { get; set; } = null!;
    //    public DropRequestStatusCodeDto? StatusCode { get; set; }
    //}

    public class DropRequestStatusCodeDto
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
    }

    public class DropRequestDto
    {
        public Guid Id { get; set; }
        // Add additional fields as needed
    }

    public class LookUpCodeDto
    {
        public Guid Id { get; set; }
        public Guid StatusTypeId { get; set; }
        [Required, MaxLength(100)]
        public string Name { get; set; } = null!;
        [MaxLength(255)]
        public string? Description { get; set; }
        public byte[] RowVersion { get; set; } = null!;
        public int Order { get; set; }
        public bool IsActive { get; set; }
    }

    public class LookUpTypeDto
    {
        public Guid Id { get; set; }
        [Required, MaxLength(100)]
        public string Name { get; set; } = null!;
        public bool IsActive { get; set; }
    }

 
}