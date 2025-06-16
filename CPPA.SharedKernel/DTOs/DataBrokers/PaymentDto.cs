using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CPPA.SharedKernel.DTOs.DataBrokers
{
    public class PaymentDto
    {
        public Guid Id { get; set; }
        public Guid DatabrokerId { get; set; }
        public decimal? Amount { get; set; }
        public DateTime PaymentDate { get; set; }
        public Guid PaymentStatusId { get; set; }
        public Guid FinancialYearId { get; set; }
        public Guid PaymentTypeId { get; set; }
    }
}
