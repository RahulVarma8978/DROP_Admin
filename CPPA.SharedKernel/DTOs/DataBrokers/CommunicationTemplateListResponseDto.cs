using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CPPA.SharedKernel.DTOs.DataBrokers
{
    public class CommunicationTemplateListResponseDto
    {
        public List<CommunicationTemplateReadDto> Items { get; set; } = new List<CommunicationTemplateReadDto>();
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
    }
}
