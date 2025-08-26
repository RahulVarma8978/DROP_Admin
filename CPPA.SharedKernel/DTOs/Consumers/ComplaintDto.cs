using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CPPA.SharedKernel.DTOs.Consumers
{
    public class ComplaintDto
    {
        public Guid Id { get; set; }

        public Guid? ConsumerGuId { get; set; }

        public Guid? DatabrokerId { get; set; }

        public Guid? CPPAStaffId { get; set; }

        public string? ZendeskTicketID { get; set; }

        [StringLength(100)]
        [Required(ErrorMessage = "First Name is required.")]
        [RegularExpression("^[a-zA-Z]+$", ErrorMessage = "First Name can only contain letters.")]
        public string ContactFirstName { get; set; } = null!;

        [StringLength(100)]
        [Required(ErrorMessage = "Last Name is required.")]
        [RegularExpression("^[a-zA-Z]+$", ErrorMessage = "Last Name can only contain letters.")]
        public string ContactLastName { get; set; } = null!;

        [StringLength(100)]
        [RegularExpression("^[a-zA-Z]*$", ErrorMessage = "Middle Name can only contain letters.")]
        public string? ContactMiddleName { get; set; }

        [StringLength(20)]
        public string? ContactSuffix { get; set; }

        [StringLength(100)]
        [Required(ErrorMessage = "Phone Number is required.")]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "Phone Number must be exactly 10 digits.")]
        public string ContactPhoneNumber { get; set; } = null!;

        [StringLength(200)]
        [Required(ErrorMessage = "Email Address is required.")]
        [EmailAddress(ErrorMessage = "Invalid email address format.")]
        public string ContactEmail { get; set; } = null!;

        [Required(ErrorMessage = "Contact Reason is required.")]
        public Guid ContactReasonId { get; set; } 

        public string? AdditionalInformation { get; set; }

        public Guid StatusId { get; set; }

        public string? Category { get; set; }
    }
}