using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CPPA.SharedKernel.DTOs.DataBrokers
{
    public class DataBrokerDto
    {
        public Guid Id { get; set; }
        public string OrganizationName { get; set; }
        public string? BusinessName { get; set; }
        public string PrimaryWebSite { get; set; }
        public string? Address { get; set; }
        public string PrimaryEmailAddress { get; set; }
        public string? PrimaryPhoneNumber { get; set; }
        public string PrimaryAddressComments { get; set; }
        public string PointOfContactLastName { get; set; }
        public string PointOfContactFirstName { get; set; }
        public string? PointOfContactMiddleName { get; set; }
        public string PointOfContactEmailAddress { get; set; }
        public string PointOfContactPhoneNumber { get; set; }
        public Guid FinancialYearId { get; set; }
        public Guid StatusCodeId { get; set; }
        public DateTime? RegistrationDate { get; set; }

        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }

        public string BusinessEINorTIN { get; set; }
        public string SecondaryFirstName { get; set; }
        public string SecondaryLastName { get; set; }
        public string SecondaryEmailAddress { get; set; }
        public string SecondaryPhoneNumber { get; set; }

        public bool OperatedAsDataBroker { get; set; }

        public string? AdditionalInformations { get; set; }
        public bool? PaymentMethod { get; set; }
        public string? FNName { get; set; }
        public string? JobTitle { get; set; }
        public DateTime? SignDate { get; set; }

        public virtual List<DataBrokerKeyDto> DataBrokerKeys { get; set; } = new List<DataBrokerKeyDto>();
        public virtual List<DatabrokerPaymentDto> DatabrokerPayments { get; set; } = new List<DatabrokerPaymentDto>();
        public virtual List<DataBrokerQuestionAnswerDto> DataBrokerQuestionAnswers { get; set; } = new List<DataBrokerQuestionAnswerDto>();
        public virtual List<DataBrokerKeyPreferenceDto> DataBrokerKeyPreferences { get; set; } = new List<DataBrokerKeyPreferenceDto>();

        public virtual LookUpCodeDto StatusCode { get; set; } = null!;

        //Adddress will be converted to JSON string and stored in Address column
        public DataBrokerAddressDto AddressFields { get; set; }

        
    }


}
