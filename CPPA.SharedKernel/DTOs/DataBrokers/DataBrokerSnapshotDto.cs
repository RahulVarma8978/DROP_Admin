using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CPPA.SharedKernel.DTOs.DataBrokers
{
    public class DataBrokerSnapshotDto
    {
        public string AccountStatus { get; set; }
        public string RegistrationStatus { get; set; }
        public string PaymentStatus { get; set; }
        public decimal PaymentAmount { get; set; }
        public DateTime? RegistrationDate { get; set; }
        public DateTime? PaymentDate { get; set; }
        public DateTime? LastActive { get; set; }
        public DateTime? DownloadDate { get; set; }
        public DateTime? UploadDate { get; set; }
    }
}
