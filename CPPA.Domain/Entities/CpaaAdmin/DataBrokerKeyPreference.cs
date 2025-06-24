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
    public class DataBrokerKeyPreference : EntityBase
    {
        [Key]
        public Guid Id { get; set; }

        public Guid DataBrokerKeyId { get; set; }

        public Guid DataPreferenceCodeId { get; set; }

        [ForeignKey("DataBrokerKeyId")]
        [InverseProperty("DataBrokerKeyPreferences")]
        public virtual DataBrokerKey DataBrokerKey { get; set; } = null!;
    }

    public class DataPreferenceCodeIds
    {
        public static readonly Guid Email = new Guid("20D4B6D8-66D0-4FA6-85BB-F55F251E1E96");
        public static readonly Guid PhoneNumber = new Guid("B5B90422-B10B-4912-91E4-40B6760043DF");
        public static readonly Guid NamePhoneNumber = new Guid("14405DB1-8855-4C8B-AFAC-39D341410BF2");
        public static readonly Guid MobileAdvertizingId = new Guid("37F70ED4-5116-45F1-9803-D0BAA00D19AF");
    }
}
