using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CPPA.Domain.Entities.Base;

namespace CPPA.Domain.Entities.CpaaAdmin
{
    public class DatabrokerPayment : EntityBase
    {
        [Key]
        [Column("id")]
        public Guid Id { get; set; }

        public Guid DatabrokerId { get; set; }

        [Column(TypeName = "decimal(10, 2)")]
        public decimal? Amount { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime PaymentDate { get; set; }

        public Guid PaymentStatusId { get; set; }

        public Guid FinancialYearId { get; set; }

        public Guid PaymentTypeId { get; set; }        

        public byte[] RowVersion { get; set; } = null!;

        public string? ReceiptNumber { get; set; }

        [ForeignKey("DatabrokerId")]
        [InverseProperty("DatabrokerPayments")]
        public virtual DataBroker Databroker { get; set; } = null!;

        [ForeignKey("FinancialYearId")]
        [InverseProperty("DatabrokerPayments")]
        public virtual FinancialYear FinancialYear { get; set; } = null!;

        [ForeignKey("PaymentStatusId")]
        public virtual LookUpCode PaymentStatus { get; set; } = null!;

        [ForeignKey("PaymentTypeId")]
        public virtual LookUpCode PaymentType { get; set; } = null!;
    }

    public class DataBrokerPaymentStatusIds
    {
        public static readonly Guid Paid = new Guid("6BCE402D-0D2E-4BE0-A1D9-99D3966AB494");
        public static readonly Guid NotPaid = new Guid("71a85871-7c6d-4976-9ba8-6a4d674928a5");
        public static readonly Guid PartiallyPaid = new Guid("6f474b53-fbfb-4fba-a48f-e9ae615af889");
    }
}
