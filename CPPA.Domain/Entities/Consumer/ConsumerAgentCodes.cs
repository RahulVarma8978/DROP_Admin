using CPPA.Domain.Entities.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CPPA.Domain.Entities.Consumer
{
    public class ConsumerAgentCodes
    {
        public Guid Id { get; set; }
        public string RelationShipToIndividualDescription { get; set; } = null!;      
    }
    public class ConsumerAgentCodesIds
    {
        public static readonly Guid Business = new Guid("7764D962-2D83-443B-93C5-1968E46F5A72");
        public static readonly Guid ParentorGuardian = new Guid("688E2DE6-14AC-4D6F-A074-75C22F80794B");
    }
}
