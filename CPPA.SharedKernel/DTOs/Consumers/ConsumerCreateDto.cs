using System;
using System.Collections.Generic;

namespace CPPA.SharedKernel.DTOs.Consumers
{
    public class ConsumerCreateDto
    {
        public Guid Id { get; set; }
        public DateTime DateOfBirth { get; set; }
        public bool IsAuthorizedAgent { get; set; }
        public Guid ConsumerStatusId { get; set; }

        public ConsumerStatusDto Status { get; set; } = new();
        public List<ConsumerNameDto> Names { get; set; } = new();
        public List<ConsumerEmailDto> Emails { get; set; } = new();
        public List<ConsumerPhoneDto> Phones { get; set; } = new();
        public List<ConsumerDeviceDto> Devices { get; set; } = new();
        public List<ConsumerZipCodeDto> ZipCodes { get; set; } = new();
        public List<ConsumerAgentDto> Agents { get; set; } = new();
    }
}
