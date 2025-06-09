using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CPPA.Domain.Entities.Base;
using CPPA.Domain.Entities.Consumer;

namespace CPPA.Domain.Entities.CpaaAdmin
{
    public class ConsumerStatusCode : EntityBase
    {
        public Guid Id { get; set; }
        public int StatusCodeId { get; set; }
        public string? Description { get; set; }

        //public virtual ICollection<Consumer> Consumers { get; set; } = new List<Consumer>();
    }
}
