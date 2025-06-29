using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CPPA.SharedKernel.DTOs.DataBrokers
{
    public class DataBrokerUserCreateDto
    {
        [Required]
        public string LoginEmail { get; set; } 

        [Required]
        public string OrganizationEinTin { get; set; }

        public Guid? DatabrokerId { get; set; }

        public DataBrokerCreateDto Databroker { get; set; } = new();
    }

}
