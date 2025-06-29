using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CPPA.SharedKernel.DTOs.DataBrokers
{
    public class DataBrokerUserDto
    {
        public Guid Id { get; set; }
        public Guid DatabrokerId { get; set; }
        [Required, MaxLength(50)]
        public string OrganizationEinTin { get; set; } = null!;
        [Required, MaxLength(100)]
        public string LoginEmail { get; set; } = null!;
        //[Required, MaxLength(200)]
        //public string CreatedBy { get; set; } = null!;
        //public DateTime CreatedAt { get; set; }
        //[MaxLength(200)]
        //public string? UpdatedBy { get; set; }
        //public DateTime? UpdatedAt { get; set; }
        //public byte[] RowVersion { get; set; } = null!;

        //public DataBrokerDto DataBroker { get; set; }
        public DataBrokerDto Databroker { get; set; }
    }

    //public class DataBrokerUserCreateDto
    //{
    //    public Guid Id { get; set; }
    //    public Guid DatabrokerId { get; set; }
    //    [Required, MaxLength(50)]
    //    public string OrganizationEinTin { get; set; } = null!;
    //    [Required, MaxLength(100)]
    //    public string LoginEmail { get; set; } = null!;

    //    public DataBrokerCreateDto Databroker { get; set; }
    //}
}
