using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CPPA.Domain.Entities.Base;

namespace CPPA.Domain.Entities.Consumer
{
    public class ConsumerStatus : EntityBase
    {
        public Guid Id { get; set; }
        public int StatusDescription { get; set; }
    }

    public class ConsumerStatusIds
    {
        public static readonly Guid Deleted = new Guid("55510992-1664-4E4F-8705-1CCE337C3946");
        public static readonly Guid Active = new Guid("9B3903BC-5C13-43DF-B95C-D39E0C996C77");
        public static readonly Guid Inactive = new Guid("A9727CDB-97C6-4EAC-9444-DD8D6D1815E4");
    }
}
