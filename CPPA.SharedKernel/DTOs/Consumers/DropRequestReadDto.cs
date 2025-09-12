using System;
using System.ComponentModel.DataAnnotations;

namespace CPPA.SharedKernel.DTOs.Consumers
{
    public class DropRequestReadDto
    {
        public Guid Id { get; set; }

        public Guid ConsumerGuid { get; set; }

        public Guid DropRequestStatusId { get; set; }

        public bool? SubmittedByAgent { get; set; }
        public byte? Rating { get; set; }
        public string? Feedback { get; set; }
        public bool? IsNotify { get; set; }
        public bool? IsSubscribe { get; set; }
        public bool? IncludeFutureDB { get; set; }

        [Required, MaxLength(200)]
        public string CreatedBy { get; set; } = null!;

        public DateTime CreatedAt { get; set; }

        [MaxLength(200)]
        public string? UpdatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }
        public byte[] RowVersion { get; set; } = null!;

        
        public StatusDto? Status { get; set; }
        public List<DropRequestStatusReadDto> DropRequestStatuses { get; set; } = new List<DropRequestStatusReadDto>();
    }

    public class StatusDto
    {
        public Guid Id { get; set; }
        public string StatusDescription { get; set; } = null!;
        public Guid StatusTypeId { get; set; }
        public StatusTypeDto? StatusType { get; set; }
    }

    public class StatusTypeDto
    {
        public Guid Id { get; set; }
        public string StatusTypeName { get; set; } = null!;
    }

    public class DropRequestStatusReadDto
    {
        public Guid Id { get; set; }
        public Guid DropRequestId { get; set; }
        public Guid DataBrokerId { get; set; }
        public Guid DropRequestStatusId { get; set; }
        public string? DatabrokerComments { get; set; }
        public string CreatedBy { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}