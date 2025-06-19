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
        public Guid Id { get; set; }
        public string TemplateName { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
        public Guid StatusCodeId { get; set; }
        public LookUpCodeDto StatusCode { get; set; }
        public bool IsActive { get; set; }
        public byte[] RowVersion { get; set; }
        public string AddedBy { get; set; }
        public DateTime AddedAt { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime UpdatedAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; }
    }
}
