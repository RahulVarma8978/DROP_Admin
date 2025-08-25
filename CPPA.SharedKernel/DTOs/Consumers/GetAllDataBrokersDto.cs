using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CPPA.SharedKernel.DTOs.Consumers
{
    public class GetAllDataBrokersDto
    {
        public Guid DatabrokerId { get; set; }
        public string DatabrokerName { get; set; } = null!;
        public Guid? RequestId { get; set; }
        public Guid? StatusCodeId { get; set; }
        public string Status { get; set; } = "N/A";
        public DateTime? UpdatedAt { get; set; }
        public bool IsSelected { get; set; }
        public bool OriginalIsSelected { get; set; }
        public string? PrimaryWebsite { get; set; }
    }
}