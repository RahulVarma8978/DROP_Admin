using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CPPA.Domain.Entities.Base;

namespace CPPA.Domain.Entities.Consumer
{
    public class Status : EntityBase
    {
        public Guid Id { get; set; }
        public string StatusDescription { get; set; } = null!;
        public Guid StatusTypeId { get; set; }

        public StatusType StatusType { get; set; } = null!;
    }

    public class StatusIds
    {
        public static readonly Guid WithDrawByConsumer = new Guid("06BA3A02-BEBD-4232-878C-03546E8C5611");
        public static readonly Guid CompletedByDataBroker = new Guid("4FFFB4AD-AF7B-4C44-A18A-1BC26F5FD617");
        public static readonly Guid PendingforSubmission = new Guid("EC9F06ED-AF32-44E3-8AF6-3AC2DD49831C");
        public static readonly Guid PostedByConsumer = new Guid("20BEFB43-D8B6-4140-A200-7B803BC6906F");
        public static readonly Guid AcknowledgedByDataBroker = new Guid("829B807F-B184-4218-9E4B-D03FE9C6DBAD");
        public static readonly Guid PulledByDataBroker = new Guid("B2DF094E-E8E0-48B6-B65A-D1E2F4DD2754");
    }
    
}
