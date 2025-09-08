using CPPA.Domain.Entities.Base;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace CPPA.Domain.Entities.Consumer
{
    public class ConsumerAgent:EntityBase
    {
        public Guid Id { get; set; }
        public Guid ConsumerGuid { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string? BusinessName { get; set; }
        public bool IsActive { get; set; }
        [ForeignKey("ConsumerGuid")]
        public virtual Consumer Consumer { get; set; } = null!;
    }
}
