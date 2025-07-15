using System;
using System.Collections.Generic;

namespace CPPA.SharedKernel.DTOs.Consumers
{
    public class UpdateExcludedBrokersRequestDto
    {
        public List<DropRequestExcludedEntry> ToInsert { get; set; } = new();
        public List<DropRequestExcludedEntry> ToDelete { get; set; } = new();
    }

    public class DropRequestExcludedEntry
    {
        public Guid RequestId { get; set; }
        public Guid DataBrokerId { get; set; }
    }
}