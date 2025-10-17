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
    public class FinancialYear : EntityBase
    {
        [Key]
        public Guid Id { get; set; }

        public int Year { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime StartDate { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime EndDate { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime DueDate { get; set; }

        [Column(TypeName = "decimal(10, 2)")]
        public decimal Amount { get; set; }      

        public byte[] RowVersion { get; set; } = null!;

        [InverseProperty("FinancialYear")]
        public virtual ICollection<DataBroker> DataBrokers { get; set; } = new List<DataBroker>();

        [InverseProperty("FinancialYear")]
        public virtual ICollection<DatabrokerPayment> DatabrokerPayments { get; set; } = new List<DatabrokerPayment>();

        [InverseProperty("FinancialYear")]
        public virtual ICollection<DatabrokerAdditionalInformation> DatabrokerAdditionalInformations { get; set; } = new List<DatabrokerAdditionalInformation>();


    }
}
