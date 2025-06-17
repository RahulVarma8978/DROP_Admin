using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CPPA.SharedKernel.DTOs.DataBrokers
{
    internal class CppaUserDto
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; } = null!; 
        public string LastName { get; set; } = null!;
        public string RoleName { get; set; } = null!;
        public Guid StatusCodeId { get; set; }
        public string AddedBy { get; set; } = null!;
        public DateTime AddedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
