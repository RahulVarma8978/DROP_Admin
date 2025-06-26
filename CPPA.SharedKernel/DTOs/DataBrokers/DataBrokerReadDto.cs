using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CPPA.SharedKernel.DTOs.DataBrokers
{
    public class DataBrokerReadDto
    {
        public Guid Id { get; set; }

        [Required, MaxLength(500)]
        public string OrganizationName { get; set; } = null!;

        [MaxLength(500)]
        public string? BusinessName { get; set; }

        [Required, MaxLength(300)]
        public string PrimaryWebSite { get; set; } = null!;

        public string? Address { get; set; }

        [Required, MaxLength(200)]
        public string PrimaryEmailAddress { get; set; } = null!;

        [MaxLength(50)]
        public string? PrimaryPhoneNumber { get; set; }

        [Required]
        public string PrimaryAddressComments { get; set; } = null!;

        [Required, MaxLength(100)]
        public string PointOfContactLastName { get; set; } = null!;

        [Required, MaxLength(100)]
        public string PointOfContactFirstName { get; set; } = null!;

        [MaxLength(100)]
        public string? PointOfContactMiddleName { get; set; }

        [Required, MaxLength(100)]
        public string PointOfContactEmailAddress { get; set; } = null!;

        [Required, MaxLength(20)]
        public string PointOfContactPhoneNumber { get; set; } = null!;

        public Guid FinancialYearId { get; set; }
        public Guid StatusCodeId { get; set; }
        public Guid LookUpTypeId { get; set; } // Added

        public FinancialYearDto FinancialYear { get; set; } = null!;
        public LookUpCodeDto StatusCode { get; set; } = null!;
        public LookUpTypeDto LookUpType { get; set; } = null!;

        public byte[]? RowVersion { get; set; }

        public Guid? ParentDatabrokerId { get; set; }
        [MaxLength(4000)]
        public string? StatusChangeComments { get; set; }
        [Required, MaxLength(100)]
        public string BrokerKey { get; set; } = null!;
        public DateTime? BrokerKeyGenerationDate { get; set; }
        public DateTime? RegistrationDate { get; set; }
        [Required, MaxLength(200)]
        public string AddedBy { get; set; } = null!;
        public DateTime AddedAt { get; set; }
        [MaxLength(200)]
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; }

        public DataBrokerReadDto? ParentDatabroker { get; set; }
        public List<DataBrokerReadDto> ChildDataBrokers { get; set; } = new List<DataBrokerReadDto>();
        public List<DataBrokerUserDto> DataBrokerUsers { get; set; } = new List<DataBrokerUserDto>();
        public List<DataBrokerKeyDto> DataBrokerKeys { get; set; } = new List<DataBrokerKeyDto>();
        public List<DataBrokerPaymentDetailDto> DataBrokerPaymentDetails { get; set; } = new List<DataBrokerPaymentDetailDto>();
        public List<DataBrokerPaymentMethodDetailDto> DataBrokerPaymentMethodDetails { get; set; } = new List<DataBrokerPaymentMethodDetailDto>();
        public List<DropRequestExcludedDataBrokerDto> DropRequestExcludedDataBrokers { get; set; } = new List<DropRequestExcludedDataBrokerDto>();
        public List<DropRequestStatusDto> DropRequestStatuses { get; set; } = new List<DropRequestStatusDto>();
    }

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
        public Guid RequestId { get; set; }
        public Guid DataBrokerId { get; set; }
        [Required, MaxLength(200)]
        public string AddedBy { get; set; } = null!;
        public DateTime AddedAt { get; set; }
        [MaxLength(200)]
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public byte[] RowVersion { get; set; } = null!;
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
 
}