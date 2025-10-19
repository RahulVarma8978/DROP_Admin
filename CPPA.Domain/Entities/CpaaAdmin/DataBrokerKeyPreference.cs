using CPPA.Domain.Entities.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CPPA.Domain.Entities.CpaaAdmin
{
    public class DataBrokerKeyPreference : EntityBase
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public Guid DataBrokerId { get; set; }

        public Guid? DataBrokerKeyId { get; set; }

        public Guid DataPreferenceCodeId { get; set; }

        [ForeignKey("DataBrokerId")]
        [InverseProperty("DataBrokerKeyPreferences")]
        public virtual DataBroker DataBroker { get; set; } = null!;

        [ForeignKey("DataBrokerKeyId")]
        [InverseProperty("DataBrokerKeyPreferences")]
        public virtual DataBrokerKey? DataBrokerKey { get; set; }
    }

    public class DataPreferenceCodeIds
    {
        public static readonly Guid Email = new Guid("20D4B6D8-66D0-4FA6-85BB-F55F251E1E96");
        public static readonly Guid PhoneNumber = new Guid("B5B90422-B10B-4912-91E4-40B6760043DF");
        public static readonly Guid NamePhoneNumber = new Guid("14405DB1-8855-4C8B-AFAC-39D341410BF2");
        public static readonly Guid MobileAdvertizingId = new Guid("37F70ED4-5116-45F1-9803-D0BAA00D19AF");
        public static readonly Guid Name = new Guid("97ab08be-a06f-486a-ab12-be1d28ac99e1");
        public static readonly Guid Tvid = new Guid("F1B7D535-9E0C-4DC7-AAA7-CB259EB7A59F");
        public static readonly Guid NameVin = new Guid("A9E24C60-56ED-4ACB-9C6A-35173B5A523D");
    }
}
