using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CPPA.Domain.Entities.Base;
using CPPA.Domain.Entities.Consumer;

namespace CPPA.Domain.Entities.CpaaAdmin
{
    public class DropRequest : EntityBase
    {
        public Guid Id { get; set; }

        public Guid ConsumerGuid { get; set; }

        public Guid DropRequestStatusId { get; set; }

        public bool? SubmittedByAgent { get; set; }
        public bool? IsNotify { get; set; }
        public bool? IsSubscribe { get; set; }
        public byte? Rating { get; set; }
        public string? Feedback { get; set; }
        public bool? IncludeFutureDB { get; set; }
        [ForeignKey("ConsumerGuid")]
        public virtual CPPA.Domain.Entities.Consumer.Consumer Consumer { get; set; } = null!;

        public virtual ICollection<DropRequestExcludedDataBroker> DropRequestExcludedDataBrokers { get; set; } = new List<DropRequestExcludedDataBroker>();

        //[ForeignKey("DropRequestStatusId")]
        public virtual Status Status { get; set; } = null!;

        public virtual ICollection<DropRequestStatus> DropRequestStatuses { get; set; } = new List<DropRequestStatus>();
    }

}
