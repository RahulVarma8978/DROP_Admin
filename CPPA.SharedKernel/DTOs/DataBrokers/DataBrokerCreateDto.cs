using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CPPA.SharedKernel.DTOs.DataBrokers
{
    public class DataBrokerCreateDto
    {
        public string OrganizationName { get; set; } = null!;
        public string? BusinessName { get; set; }
        public string PrimaryWebSite { get; set; } = null!;
        public string? Address { get; set; }
        public string PrimaryEmailAddress { get; set; } = null!;
        public string? PrimaryPhoneNumber { get; set; }
        public string PrimaryAddressComments { get; set; } = null!;
        public string PointOfContactLastName { get; set; } = null!;
        public string PointOfContactFirstName { get; set; } = null!;
        public string? PointOfContactMiddleName { get; set; }
        public string PointOfContactEmailAddress { get; set; } = null!;
        public string PointOfContactPhoneNumber { get; set; } = null!;
        public Guid FinancialYearId { get; set; }
        public Guid StatusCodeId { get; set; }
        public DateTime? RegistrationDate { get; set; }


        // Secondary contact
        public string? SecondaryFirstName { get; set; }
        public string? SecondaryLastName { get; set; }
        public string? SecondaryEmailAddress { get; set; }
        public string? SecondaryPhoneNumber { get; set; }
        public string? BusinessEINorTIN { get; set; }

        // Compliance question
        public bool? OperatedAsDataBroker { get; set; }

        public DataBrokerAddressDto AddressFields { get; set; }
    }

    public class DataBrokerUpdateDto
    {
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
        public string? PointOfContactMiddleName { get; set; }
        public string PointOfContactEmailAddress { get; set; } = null!;
        public string PointOfContactPhoneNumber { get; set; } = null!;
        public Guid FinancialYearId { get; set; }
        public Guid StatusCodeId { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }

        public string? SecondaryFirstName { get; set; } = null!;
        public string? SecondaryLastName { get; set; } = null!;
        public string? SecondaryEmailAddress { get; set; } = null!;
        public string? SecondaryPhoneNumber { get; set; } = null!;

        public DateTime? RegistrationDate { get; set; }
        public string? BusinessEINorTIN { get; set; }
        public bool? OperatedAsDataBroker { get; set; }


        public DataBrokerAddressDto AddressFields { get; set; }

        public string? AdditionalInformations { get; set; }
        public bool? PaymentMethod { get; set; }
        public string? FNName { get; set; }
        public string? JobTitle { get; set; }
        public DateTime? SignDate { get; set; }
    }

  
}
