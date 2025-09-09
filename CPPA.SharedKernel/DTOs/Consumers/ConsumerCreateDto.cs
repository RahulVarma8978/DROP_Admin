using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CPPA.SharedKernel.DTOs.Consumers
{
    public class ConsumerCreateDto
    {
        public Guid Id { get; set; }
        public string DateOfBirth { get; set; }
        public bool IsAuthorizedAgent { get; set; }
        public Guid ConsumerStatusId { get; set; }

        public ConsumerStatusDto Status { get; set; } = new();
        public List<ConsumerNameDto> Names { get; set; } = new();
        public List<ConsumerEmailDto> Emails { get; set; } = new();
        public List<ConsumerPhoneDto> Phones { get; set; } = new();
        public List<ConsumerDeviceDto> Devices { get; set; } = new();
        public List<ConsumerZipCodeDto> ZipCodes { get; set; } = new();
        public List<ConsumerMAIDDto> MAIDs { get; set; } = new();
        public List<ConsumerTVIDDto> TVIDs { get; set; } = new();
        public List<ConsumerVINDto> VINs { get; set; } = new();
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public ConsumerAgentDto? Agents { get; set; } = null;
        public List<DropRequestCreateDto> DropRequests { get; set; } = new();

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public ConsumerIdentityFormDto? NewItems { get; set; } = null;
    }
}
