using System;
using System.ComponentModel.DataAnnotations;

namespace CPPA.Domain.Entities.Base
{
    public abstract class EntityBase
    {
        public string CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }

        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }

        [Timestamp]
        public byte[] RowVersion { get; set; }
    }
}
