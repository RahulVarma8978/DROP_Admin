using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CPPA.SharedKernel.DTOs.DataBrokers
{
    public class DataBrokerUserCreateResponseDto
    {
        public bool Success { get; set; }

        public Guid? DatabrokerId { get; set; }

        public string Message { get; set; }

        public bool BusinessEmailAlreadyExist { get; set; }
    }
}