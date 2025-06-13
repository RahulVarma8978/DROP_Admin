using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CPPA.Domain.Entities.Base;

namespace CPPA.Domain.Entities.CpaaAdmin
{
    public class Payment : EntityBase
    {
        [Key]
        [Column("id")]
        public Guid Id { get; set; }

        [Required]
        public Guid DatabrokerId { get; set; }

        [ForeignKey("DatabrokerId")]
        public virtual DataBroker DataBroker { get; set; }

        [Column(TypeName = "decimal(10, 2)")]
        public decimal? Amount { get; set; }

        public DateTime PaymentDate { get; set; }

        [Required]
        public Guid PaymentStatusId { get; set; }

        [ForeignKey("PaymentStatusId")]
        public virtual LookUpCode PaymentStatus { get; set; }

        [Required]
        public Guid FinancialYearId { get; set; }

        [ForeignKey("FinancialYearId")]
        public virtual FinancialYear FinancialYear { get; set; }

        [Required]
        public Guid PaymentTypeId { get; set; }

        [ForeignKey("PaymentTypeId")]
        public virtual LookUpCode PaymentType { get; set; }
    }
}
