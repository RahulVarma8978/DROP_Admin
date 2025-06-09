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

        [ForeignKey("DatabrokerId")]
        public virtual DataBroker Databroker { get; set; } = null!;

        [ForeignKey("FinancialYearId")]
        public virtual FinancialYear FinancialYear { get; set; } = null!;

        [ForeignKey("PaymentStatusId")]
        public virtual LookUpCode PaymentStatus { get; set; } = null!;
    }

}
