using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CPPA.SharedKernel.DTOs.CppaUsers
{
    public class CppaUserCreateDto
    {
        public Guid Id { get; set; }
        [Required, MaxLength(100)]
        public string FirstName { get; set; }
        [Required, MaxLength(100)]
        public string LastName { get; set; } 
        [Required, MaxLength(100)]
        public string RoleName { get; set; } 
        public Guid StatusCodeId { get; set; }
        [Required, MaxLength(100)]
        public string Url { get; set; }
        public string Email { get; set; }

        public byte[]? RowVersion { get; set; }
        public string AddedBy { get; set; } = null!;
        public DateTime AddedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
