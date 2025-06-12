using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CPPA.SharedKernel.DTOs.DataBrokers
{
    public class CommunicationTemplateReadDto
    {
        [Key]
        public Guid Id { get; set; }

        [StringLength(100)]
        public string TemplateName { get; set; } = null!;

        [StringLength(200)]
        public string? Subject { get; set; }

        public string? Body { get; set; }

        public Guid StatusCodeId { get; set; }

        public bool IsActive { get; set; }

        public byte[] RowVersion { get; set; } = null!;
    }
}
