using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CPPA.SharedKernel.DTOs.DataBrokers
{
    public class DataDownloadDto
    {
        public Guid Id { get; set; }
        public string HashedData { get; set; } = null!;
        public string DataType { get; set; } = null!;
    }
}
