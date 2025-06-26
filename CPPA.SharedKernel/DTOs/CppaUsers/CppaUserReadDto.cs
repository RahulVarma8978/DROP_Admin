using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CPPA.SharedKernel.DTOs.CppaUsers
{
    public class CppaUserReadDto
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; }
        public string RoleName { get; set; } = null!;
        public string Url { get; set; } = null!;
        public string Email { get; set; }
        public Guid StatusCodeId { get; set; }
        public string Status { get; set; }
        public string AddedBy { get; set; }
        public DateTime AddedAt { get; set; }
    }
}
