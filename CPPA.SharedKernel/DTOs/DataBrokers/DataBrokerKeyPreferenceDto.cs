using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CPPA.SharedKernel.DTOs.DataBrokers
{
    public class DataBrokerKeyPreferenceDto
    {
        public Guid Id { get; set; }
        public Guid DataBrokerKeyId { get; set; }
        public Guid DataPreferenceCodeId { get; set; }
    }
}
