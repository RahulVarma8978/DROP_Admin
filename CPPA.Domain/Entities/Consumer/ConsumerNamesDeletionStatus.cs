using CPPA.Domain.Entities.Base;
using CPPA.Domain.Entities.Consumer;
using CPPA.Domain.Entities.CpaaAdmin;

namespace CPPA.Domain.Entities.Consumers
{
    public class ConsumerNamesDeletionStatus : EntityBase
    {
        public Guid Id { get; set; }
        public Guid RequestId { get; set; }
        public Guid DataBrokerId { get; set; }
        public string ConsumerName { get; set; } = null!;
        public Guid DeletionStatusId { get; set; }
        public Guid HashTypeId { get; set; }
        public LookUpCode LookUpCode { get; set; }
        public DropRequest DropRequest { get; set; } = null!;
        public DataBroker DataBroker { get; set; } = null!;
        public DeletionStatus DeletionStatus { get; set; } = null!;
    }

    public class ConcatenatedHashCodeIds
    {
        public static readonly Guid NameDOBZip = new Guid("9061A3DB-F03A-422F-9FE1-1F3F83609A57");
        public static readonly Guid NamePhoneNumber = new Guid("FBB1A014-C1AD-40A4-AF7C-11E784B673A1");
    }
}
