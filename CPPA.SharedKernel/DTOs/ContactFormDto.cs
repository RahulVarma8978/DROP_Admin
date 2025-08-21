using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CPPA.SharedKernel.DTOs
{
    public class ContactFormModelDto
    {
        [Required, StringLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [StringLength(50)]
        public string? MiddleName { get; set; }

        [Required, StringLength(50)]
        public string LastName { get; set; } = string.Empty;

        [StringLength(20)]
        public string? Suffix { get; set; }

        [Required, EmailAddress, StringLength(200)]
        public string Email { get; set; } = string.Empty;

        [Required, Phone, StringLength(10, MinimumLength =10)]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required]
        public UserRole Role { get; set; } = UserRole.DataBroker;

        [Required]
        public string Reason { get; set; } = string.Empty;

        [Required, StringLength(4000, MinimumLength = 10)]
        public string Message { get; set; } = string.Empty;

        // Support fields
        public string? Language { get; set; } = "en"; // simple translate option
        public bool FromAppealFlow { get; set; } = false; // locks Reason when true
    }

    public enum UserRole
    {
        Consumer,
        DataBroker
    }
}
