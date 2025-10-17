using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CPPA.SharedKernel.DTOs.DataBrokers
{
    public class DatabrokerAdditionalInformationtUpdateDto
    {
        public Guid Id { get; set; }
        public Guid DatabrokerId { get; set; }
        public Guid? FinancialYearId { get; set; }
        public string? AdditionalInformation { get; set; }
        public string? PaymentMethod { get; set; }
        public string? ReceiptNumber { get; set; }
        public string? Name { get; set; }
        public string? JobTitle { get; set; }
        public DateTime DateSign { get; set; }
        public string AddedBy { get; set; } = null!;
        public DateTime AddedAt { get; set; }
        [MaxLength(200)]
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public byte[] RowVersion { get; set; } = null!;
    }
}
