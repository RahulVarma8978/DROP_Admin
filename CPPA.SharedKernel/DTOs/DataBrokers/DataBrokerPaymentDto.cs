using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CPPA.SharedKernel.DTOs.DataBrokers
{
    public class DatabrokerPaymentDto
    {
        public Guid Id { get; set; }

        public Guid DatabrokerId { get; set; }

        public decimal? Amount { get; set; }

        public DateTime PaymentDate { get; set; }

        public Guid PaymentStatusId { get; set; }

        public Guid FinancialYearId { get; set; }

        public Guid PaymentTypeId { get; set; }

        public byte[] RowVersion { get; set; } = null!;

        public string? ReceiptNumber { get; set; }

        public virtual FinancialYearDto FinancialYear { get; set; } = null!;

        public virtual LookUpCodeDto PaymentStatus { get; set; } = null!;

        public virtual LookUpCodeDto PaymentType { get; set; } = null!;
        //public virtual DataBrokerDto Databroker { get; set; } = null!;
    }

    public class DatabrokerPaymentCreateDto
    {
        public Guid DatabrokerId { get; set; }

        public decimal? Amount { get; set; }

        public DateTime PaymentDate { get; set; }

        public Guid PaymentStatusId { get; set; }

        public Guid? FinancialYearId { get; set; }

        public Guid PaymentTypeId { get; set; }

        public string? ReceiptNumber { get; set; }
    }
}
