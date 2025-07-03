using CPPA.Domain.Entities.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CPPA.Domain.Entities.Consumer
{
    public class Consumer : EntityBase
    {
        [Key]
        public Guid Id { get; set; }
        [StringLength(100)]
        [Required]
        public string DateOfBirth { get; set; } = null!;
        public bool IsAuthorizedAgent { get; set; }
        public Guid ConsumerStatusId { get; set; }

        [ForeignKey("ConsumerStatusId")]
        public virtual ConsumerStatus ConsumerStatus { get; set; } = null!;
        [InverseProperty("Consumer")]
        public ICollection<ConsumerAgent> Agents { get; set; } = new List<ConsumerAgent>();

        [InverseProperty("Consumer")]
        public ICollection<ConsumerName> Names { get; set; } = new List<ConsumerName>();

        [InverseProperty("Consumer")]
        public ICollection<ConsumerEmail> Emails { get; set; } = new List<ConsumerEmail>();

        [InverseProperty("Consumer")]
        public ICollection<ConsumerPhone> Phones { get; set; } = new List<ConsumerPhone>();

        [InverseProperty("Consumer")]
        public ICollection<ConsumerDevice> Devices { get; set; } = new List<ConsumerDevice>();

        [InverseProperty("Consumer")]
        public ICollection<ConsumerZipCode> ZipCodes { get; set; } = new List<ConsumerZipCode>();

    }
}