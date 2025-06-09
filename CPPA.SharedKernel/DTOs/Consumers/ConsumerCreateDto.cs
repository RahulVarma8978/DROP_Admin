using System;
using System.Collections.Generic;

namespace CPPA.SharedKernel.DTOs.Consumers
{
    public class ConsumerCreateDto
    {
        public DateTime DateOfBirth { get; set; }
        public bool IsAuthorizedAgent { get; set; }

        public List<ConsumerNameDto> Names { get; set; } = new();
        public List<ConsumerEmailDto> Emails { get; set; } = new();
        public List<ConsumerPhoneDto> Phones { get; set; } = new();
        public List<ConsumerDeviceDto> Devices { get; set; } = new();
        public List<ConsumerZipCodeDto> ZipCodes { get; set; } = new();
    }
}
