using CPPA.SharedKernel.DTOs.DataBrokers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CPPA.DROP.Admin.UI.Services.Databroker.Models
{
    public class DatabrokerGridResponse
    {
        public string Status => StatusCode?.Name;
        public string PaymentStatus { get; set; }
        public decimal PaymentAmount { get; set; }
        public DateTime? LastActive { get; set; }
        public Guid Id { get; set; }
        public string OrganizationName { get; set; } = null!;
        public string? BusinessName { get; set; }
        public string PrimaryWebSite { get; set; } = null!;
        public string? Address { get; set; }
        public string PrimaryEmailAddress { get; set; } = null!;
        public string? PrimaryPhoneNumber { get; set; }
        public string PrimaryAddressComments { get; set; } = null!;
        public string PointOfContactLastName { get; set; } = null!;
        public string PointOfContactFirstName { get; set; } = null!;
        public string? PointOfContactMidddleName { get; set; }
        public string PointOfContactEmailAddress { get; set; } = null!;
        public string PointOfContactPhoneNumber { get; set; } = null!;
        public Guid FinancialYearId { get; set; }
        public Guid StatusCodeId { get; set; }
        public Guid LookUpTypeId { get; set; }
        public FinancialYearDto? FinancialYear { get; set; }
        public LookUpCodeDto? StatusCode { get; set; }
        public LookUpTypeDto? LookUpType { get; set; }
        public byte[]? RowVersion { get; set; }
        public Guid? ParentDatabrokerId { get; set; }
        public string? StatusChangeComments { get; set; }
        public string BrokerKey { get; set; } = null!;
        public DateTime? BrokerKeyGenerationDate { get; set; }
        public DateTime? RegistrationDate { get; set; }
        public string AddedBy { get; set; } = null!;
        public DateTime AddedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public Guid? StateCodeId { get; set; }
        public Guid? CountryCodeId { get; set; }
        public StateCodeDto? StateCode { get; set; }
        public CountryCodeDto? CountryCode { get; set; }
        public DatabrokerGridResponse? ParentDatabroker { get; set; }
        public List<DatabrokerGridResponse> ChildDataBrokers { get; set; } = new List<DatabrokerGridResponse>();
        public List<DataBrokerUserDto> DataBrokerUsers { get; set; } = new List<DataBrokerUserDto>();
        public List<DataBrokerKeyDto> DataBrokerKeys { get; set; } = new List<DataBrokerKeyDto>();
        public List<DataBrokerPaymentDetailDto> DataBrokerPaymentDetails { get; set; } = new List<DataBrokerPaymentDetailDto>();
        public List<DataBrokerPaymentMethodDetailDto> DataBrokerPaymentMethodDetails { get; set; } = new List<DataBrokerPaymentMethodDetailDto>();
        public List<DropRequestExcludedDataBrokerDto> DropRequestExcludedDataBrokers { get; set; } = new List<DropRequestExcludedDataBrokerDto>();
        public List<DropRequestStatusDto> DropRequestStatuses { get; set; } = new List<DropRequestStatusDto>();
      
    }

    public class DataBrokerListResponseDto
    {
        public List<DatabrokerGridResponse> Items { get; set; } = new List<DatabrokerGridResponse>();
        public int TotalRecords { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
    }

    // Supporting DTOs (aligned with DataBrokerReadDto)
    public class FinancialYearDto
    {
        public Guid Id { get; set; }
        public int CurrentYear { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public DateTime DueDate { get; set; }
        public decimal Amount { get; set; }
    }

    public class LookUpCodeDto
    {
        public Guid Id { get; set; }
        public Guid StatusTypeId { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public int Order { get; set; }
        public bool IsActive { get; set; }
    }

    public class LookUpTypeDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public bool IsActive { get; set; }
    }

    public class StateCodeDto
    {
        public Guid StateID { get; set; }
        public string StateName { get; set; } = null!;
        public string StateAbbreviation { get; set; } = null!;
    }

    public class CountryCodeDto
    {
        public Guid CountryId { get; set; }
        public string CountryDescription { get; set; } = null!;
        public string CountryAbbreviation { get; set; } = null!;
    }

    public class DataBrokerUserDto
    {
        public Guid Id { get; set; }
        public Guid DatabrokerId { get; set; }
        public string OrganizationEinTin { get; set; } = null!;
        public string LoginEmail { get; set; } = null!;
        public string? Password { get; set; }
    }

    public class DataBrokerKeyDto
    {
        public Guid Id { get; set; }
        public Guid DatabrokerId { get; set; }
        public string BrokerKey { get; set; } = null!;
        public Guid DataPreferenceId { get; set; }
        public DateTime BrokerKeyActiveDate { get; set; }
        public DateTime? BrokerKeyInActiveDate { get; set; }
        public DataPreferenceDto? DataPreference { get; set; }
    }

    public class DataPreferenceDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
    }

    public class DataBrokerPaymentDetailDto
    {
        public Guid PaymentId { get; set; }
        public Guid DataBrokerId { get; set; }
        public int PaymentYear { get; set; }
        [Required, MaxLength(100)]
        public string PaymentMethod { get; set; } = null!;
        public decimal PaymentAmount { get; set; }
        public int PaymentStatus { get; set; }
        public DateTime PaymentDate { get; set; } // Added
        public Guid? StatusCodeId { get; set; }
        [Required, MaxLength(200)]
        public string AddedBy { get; set; } = null!;
        public DateTime AddedAt { get; set; }
        [MaxLength(200)]
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public byte[] RowVersion { get; set; } = null!;
        public DataBrokerPaymentStatusCodeDto? StatusCode { get; set; }
    }

    public class DataBrokerPaymentStatusCodeDto
    {
        public Guid Id { get; set; }
        public int StatusCodeId { get; set; }
        public string? Description { get; set; }
    }

    public class DataBrokerPaymentMethodDetailDto
    {
        public Guid Id { get; set; }
        public Guid DataBrokerId { get; set; }
        public string PaymentMethod { get; set; } = null!;
        public string? AutoPay { get; set; }
        public string? BankName { get; set; }
        public string? BankAccountName { get; set; }
        public string? AccountNumber { get; set; }
        public string? RoutingNumber { get; set; }
        public string? CardType { get; set; }
        public string? CardNumber { get; set; }
        public string? NameOnCard { get; set; }
        public DateTime? ExpirationDate { get; set; }
    }

    public class DropRequestExcludedDataBrokerDto
    {
        public Guid Id { get; set; }
        public Guid RequestId { get; set; }
        public Guid DataBrokerId { get; set; }
    }

    public class DropRequestStatusDto
    {
        public Guid Id { get; set; }
        public Guid RequestId { get; set; }
        public Guid DataBrokerId { get; set; }
        public Guid StatusCodeId { get; set; }
        public string? DatabrokerComments { get; set; }
        public DropRequestStatusCodeDto? StatusCode { get; set; }
    }

    public class DropRequestStatusCodeDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
    }
}