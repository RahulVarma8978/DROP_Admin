using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CPPA.SharedKernel.DTOs.DataBrokers
{
    public class DataBrokerSnapshotDto
    {
        public Guid AccountStatusId { get; set; }
        public string AccountStatus { get; set; }
        public string RegistrationStatus { get; set; }
        public string PaymentStatus { get; set; }
        public decimal PaymentAmount { get; set; }
        public DateTime? RegistrationDate { get; set; }
        public DateTime? PaymentDueDate { get; set; }
        public DateTime? LastActive { get; set; }
        public DateTime? DownloadDate { get; set; }
        public DateTime? UploadDate { get; set; }
        public bool AnnualRegistrationComplete { get; set; }
        public DateTime? AnnualRegistrationDate { get; set; }
        public DateTime? LastPaymentDate { get; set; }
        public decimal? LastPayment { get; set; }
        public string LastPaymentMethod { get; set; }
        public string LastPaymentId { get; set; }
        public string LastPaymentReceiptNumber { get; set; }
        public bool CurrentFinYearPaymentMade { get; set; }
    }
}
