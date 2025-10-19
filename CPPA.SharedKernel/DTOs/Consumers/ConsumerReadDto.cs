using CPPA.SharedKernel.DTOs.Security;
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CPPA.SharedKernel.DTOs.Consumers
{
    public class ConsumerReadDto
    {
        public Guid Id { get; set; }
        public string DateOfBirth { get; set; }
        public bool IsAuthorizedAgent { get; set; }
        public List<ConsumerNameDto> Names { get; set; } = new();
        public List<ConsumerEmailDto> Emails { get; set; } = new();
        public List<ConsumerPhoneDto> Phones { get; set; } = new();
        public List<ConsumerDeviceDto> Devices { get; set; } = new();
        public List<ConsumerZipCodeDto> ZipCodes { get; set; } = new();
        public List<ConsumerMAIDDto> MAIDs { get; set; } = new();
        public List<ConsumerTVIDDto> TVIDs { get; set; } = new();
        public List<ConsumerVINDto> VINs { get; set; } = new();
        public List<DropRequestReadDto> DropRequests { get; set; } = new();

        public ConsumerAgentDto? Agents { get; set; } = null;
        public string? CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }

        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public byte[]? RowVersion { get; set; }
    }

}

