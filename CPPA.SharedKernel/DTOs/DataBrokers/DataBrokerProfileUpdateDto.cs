using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CPPA.SharedKernel.DTOs.DataBrokers
{
    public class DataBrokerProfileUpdateDto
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
        public DateTime? RegistrationDate { get; set; }
        public Guid FinancialYearId { get; set; }
        public Guid StatusCodeId { get; set; }
        public Guid LookUpTypeId { get; set; }
        public Guid? ParentDatabrokerId { get; set; }

        [MaxLength(200)]
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; } = null!;
        public byte[]? RowVersion { get; set; }
    }

}
