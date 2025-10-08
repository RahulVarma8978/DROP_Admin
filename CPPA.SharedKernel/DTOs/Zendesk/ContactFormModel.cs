using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CPPA.SharedKernel.DTOs.Zendesk
{
    public class ContactFormModel
    {
        [Required] public string FirstName { get; set; } = string.Empty;
        public string? MiddleName { get; set; }
        [Required] public string LastName { get; set; } = string.Empty;
        public string? Suffix { get; set; }
        [Required, EmailAddress] public string Email { get; set; } = string.Empty;
        [Required, Phone] public string Phone { get; set; } = string.Empty;
        [Required] public UserRole Role { get; set; } = UserRole.Consumer;
        [Required] public string? Reason { get; set; }
        [Required, MinLength(10), MaxLength(4000)] public string Message { get; set; } = string.Empty;
        public bool IsAppealFlow { get; set; }
        public string Subtype { get; set; }
        public string SourceOfOrigination { get; set; }
    }
}
