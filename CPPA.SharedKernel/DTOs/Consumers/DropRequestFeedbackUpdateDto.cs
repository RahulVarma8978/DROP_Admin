using System;

namespace CPPA.SharedKernel.DTOs.Consumers
{
    public class DropRequestFeedbackUpdateDto
    {
        public Guid Id { get; set; }
        public byte? Rating { get; set; }
        public string? Feedback { get; set; }
        public bool? IsNotify { get; set; }
        public bool? IsSubscribe { get; set; }
        public bool? IncludeFutureDB { get; set; }
    }
}