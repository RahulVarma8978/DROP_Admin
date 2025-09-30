using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CPPA.Domain.Entities.Base;

namespace CPPA.Domain.Entities.Consumer
{
    public class DeletionStatus : EntityBase
    {
        public Guid Id { get; set; }
        public string StatusDescription { get; set; } = null!;
    }

    public class DeletionStatusIds
    {
        public static readonly Guid DeletionFailed = new Guid("CA948D90-1B7F-4F7F-84F9-2CFCD5A2958D");
        public static readonly Guid ReadyForDeletion = new Guid("14B8DB84-A143-4993-9A97-613D7D33E033");
        public static readonly Guid Recover = new Guid("8B1BC37C-479D-482B-A721-7B0B543CD09E");
        public static readonly Guid DeletionCompleted = new Guid("9924CDEB-DEA2-4BB2-BF1B-8E8A985222B0");
        public static readonly Guid NotFound = new Guid("3142D2D1-E26D-4515-A712-E849B02E8DAC");
        public static readonly Guid Exempted = new Guid("17111c29-c8b2-4a5f-b05b-75ab357453d8");
        public static readonly Guid OptedOut = new Guid("277fe1f0-4d28-4427-b9e5-f1aa588af928");
        public static readonly Guid Removed = new Guid("78F82292-D552-4CEA-A1EF-34574854B8F6");

    }
}
