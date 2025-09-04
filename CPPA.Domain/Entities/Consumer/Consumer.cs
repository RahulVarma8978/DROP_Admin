using CPPA.Domain.Entities.Base;
using CPPA.Domain.Entities.CpaaAdmin;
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
        public ConsumerStatus ConsumerStatus { get; set; } = null!;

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
        [InverseProperty("Consumer")]
        public ICollection<ConsumerMAID> MAIDs { get; set; } = new List<ConsumerMAID>();
        [InverseProperty("Consumer")]
        public ICollection<ConsumerTVID> TVIDs { get; set; } = new List<ConsumerTVID>();
        [InverseProperty("Consumer")]
        public ICollection<ConsumerVIN> VINs { get; set; } = new List<ConsumerVIN>();
        [InverseProperty("Consumer")]
        public ConsumerAgent? Agents { get; set; } = null;
        [InverseProperty("Consumer")]
        public ICollection<DropRequest> DropRequests { get; set; } = new List<DropRequest>();

    }
}