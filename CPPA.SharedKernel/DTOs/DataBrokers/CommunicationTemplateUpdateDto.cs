using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CPPA.SharedKernel.DTOs.DataBrokers
{
    public class CommunicationTemplateUpdateDto
    {
        public Guid Id { get; set; }

        [Required, MaxLength(100)]
        public string TemplateName { get; set; }

        [MaxLength(200)]
        public string Subject { get; set; }

        public string Body { get; set; }

        [Required]
        public Guid StatusCodeId { get; set; }

        [Required]
        public bool IsActive { get; set; }

        public byte[] RowVersion { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
