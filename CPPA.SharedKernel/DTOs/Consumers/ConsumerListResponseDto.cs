using System;
using System.Collections.Generic;

namespace CPPA.SharedKernel.DTOs.Consumers
{
    public class ConsumerListResponseDto
    {
        public IReadOnlyList<ConsumerReadDto> Items { get; set; } = new List<ConsumerReadDto>();
        public int TotalRecords { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
    }
}