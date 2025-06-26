using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CPPA.Domain.Entities.Base;

namespace CPPA.Domain.Entities.Consumer
{
    public class StatusType : EntityBase
    {
        public Guid Id { get; set; }
        public string StatusTypeName { get; set; } = null!;

        public ICollection<Status> Statuses { get; set; } = new List<Status>();
    }

    public class StatusTypeIds
    {
        public static readonly Guid DropRequestStatus = new Guid("A62AEA6A-F22A-4908-B8F1-D8E608C6E828");
    }
}
