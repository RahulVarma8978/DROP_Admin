using CPPA.SharedKernel.DTOs.DataBrokers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CPPA.SharedKernel.DTOs.CppaUsers
{
    public class CppaUserListResponseDto
    {
        public List<CppaUserReadDto> Items { get; set; } = new List<CppaUserReadDto>();
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
    }
}
