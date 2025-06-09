using CPPA.Domain.Entities.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CPPA.Domain.Entities.CpaaAdmin
{
    public class DropRequestExcludedDataBroker : EntityBase
    {
        [Key]
        public Guid Id { get; set; }

        public Guid DropRequestId { get; set; }

        public Guid DataBrokerId { get; set; }    

        public byte[] RowVersion { get; set; } = null!;

        [ForeignKey("DataBrokerId")]
        public virtual DataBroker DataBroker { get; set; } = null!;

        [ForeignKey("DropRequestId")]
        public virtual DropRequest DropRequest { get; set; } = null!;
    }
}
