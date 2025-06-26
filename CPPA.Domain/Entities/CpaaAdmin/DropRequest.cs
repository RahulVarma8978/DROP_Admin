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
    public class DropRequest : EntityBase
    {
        [Key]
        public Guid Id { get; set; }

        public Guid ConsumerId { get; set; }

        public Guid DropRequestStatusId { get; set; }

        public bool? SubmittedByAgent { get; set; }       

        public byte[] RowVersion { get; set; } = null!;

        [ForeignKey("ConsumerId")]
        public virtual CPPA.Domain.Entities.Consumer.Consumer Consumer { get; set; } = null!;

        public virtual ICollection<DropRequestExcludedDataBroker> DropRequestExcludedDataBrokers { get; set; } = new List<DropRequestExcludedDataBroker>();

        [ForeignKey("StatusCodeId")]
        public virtual LookUpCode StatusCode { get; set; } = null!;
    }

}
