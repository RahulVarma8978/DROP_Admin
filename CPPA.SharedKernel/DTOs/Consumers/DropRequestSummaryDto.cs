using System;
using System.Collections.Generic;

namespace CPPA.SharedKernel.DTOs.Consumers
{
    public class DropRequestSummaryDto
    {
        public Guid ConsumerGuid { get; set; }
        public Guid RequestId { get; set; }
        public string DropRequestStatus { get; set; } = string.Empty;
        public string DropRequestDate { get; set; } = string.Empty;
        public int TotalDataBrokers { get; set; }
        public Dictionary<string, int> StatusWiseCount { get; set; } = new();
        public List<StatusCountDto> StatusCounts { get; set; } = new();
    }

    public class StatusCountDto
    {
        public Guid StatusId { get; set; }
        public string Status { get; set; } = string.Empty;
        public int Count { get; set; }
    }
}