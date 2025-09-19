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
    public class DataBrokerUser : EntityBase
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public Guid DatabrokerId { get; set; }

        [StringLength(50)]
        public string OrganizationEinTin { get; set; } = null!;

        [StringLength(100)]
        public string LoginEmail { get; set; } = null!;       

        //public byte[] RowVersion { get; set; } = null!;

        [ForeignKey("DatabrokerId")]
        [InverseProperty("DataBrokerUsers")]
        public virtual DataBroker Databroker { get; set; } = null!;
    }

}
