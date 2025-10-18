using CPPA.Domain.Entities.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CPPA.Domain.Entities.CpaaAdmin
{
    public class DatabrokerAdditionalInformation: EntityBase
    {
        [Key]
        [Column("id")]
        public Guid Id { get; set; }

        public Guid DatabrokerId { get; set; }

        public Guid FinancialYearId { get; set; }

        public string AdditionalInformation { get; set; }

        public string PaymentMethod { get; set; }
        public string Name { get; set; }
        public string JobTitle { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime DateSign { get; set; }


        public byte[] RowVersion { get; set; } = null!;

        [ForeignKey("DatabrokerId")]
        [InverseProperty("DatabrokerAdditionalInformations")]
        public virtual DataBroker Databroker { get; set; } = null!;

        [ForeignKey("FinancialYearId")]
        [InverseProperty("DatabrokerAdditionalInformations")]
        public virtual FinancialYear FinancialYear { get; set; } = null!;


    }
}
