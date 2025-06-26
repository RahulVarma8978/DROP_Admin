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

    public class DataBrokerPaymentTypeIds
    {
        public static readonly Guid Cash = new Guid("AAC953B4-69BD-4161-A878-2DFBDFE1F474");
        public static readonly Guid DebitCards = new Guid("2A9E06CF-5916-4347-BD2E-4FB89FD64BA4");
        public static readonly Guid Checks = new Guid("097EC047-B860-44DE-9094-834C1F75B651");
        public static readonly Guid CreditCard = new Guid("25F947DA-4E1B-40FF-B0E6-C2FC7130E343");
        public static readonly Guid eChecks = new Guid("4088AB3B-49D3-4DCE-8AEF-F657F14636E0");
        public static readonly Guid BankTransfer = new Guid("A10D69F6-F459-4014-B747-FCEC6D668306");
    }
}
