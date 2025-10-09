using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CPPA.Domain.Entities.Base;

namespace CPPA.Domain.Entities.CpaaAdmin
{
    public class DataBrokerKey : EntityBase
    {
        [Key]
        public Guid Id { get; set; }

        public Guid DataBrokerId { get; set; }

        [StringLength(100)]
        public string? BrokerKey { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime StartDate { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? EndDate { get; set; }

        public Guid StatusCodeId { get; set; }      

        public byte[] RowVersion { get; set; } = null!;

        [ForeignKey("DataBrokerId")]
        [InverseProperty("DataBrokerKeys")]
        public virtual DataBroker DataBroker { get; set; } = null!;

        [ForeignKey("StatusCodeId")]
        [InverseProperty("DataBrokerKeys")]
        public virtual LookUpCode StatusCode { get; set; } = null!;

        public virtual ICollection<DataBrokerKeyPreference> DataBrokerKeyPreferences { get; set; } = new List<DataBrokerKeyPreference>();
    }
}
