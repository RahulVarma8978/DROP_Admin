using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CPPA.SharedKernel.DTOs.DataBrokers
{
    public class DataBrokerPaymentDetailDto
    {
        public Guid PaymentId { get; set; }
        public Guid DataBrokerId { get; set; }
        public int PaymentYear { get; set; }
        [Required, MaxLength(100)]
        public string PaymentMethod { get; set; } = null!;
        public decimal PaymentAmount { get; set; }
        public int PaymentStatus { get; set; }
        public DateTime PaymentDate { get; set; } // Added
        public Guid? StatusCodeId { get; set; }
        [Required, MaxLength(200)]
        public string AddedBy { get; set; } = null!;
        public DateTime AddedAt { get; set; }
        [MaxLength(200)]
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public byte[] RowVersion { get; set; } = null!;
        public DataBrokerPaymentStatusCodeDto? StatusCode { get; set; }
    }
}
