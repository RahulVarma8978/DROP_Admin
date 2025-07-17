using CPPA.Domain.Entities.Base;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace CPPA.Domain.Entities.Consumer
{
    public class ConsumerAgent:EntityBase
    {
        public Guid Id { get; set; }
        public Guid ConsumerGuid { get; set; }
        public Guid RelationshipToIndividualId { get; set; }  
        public string? BusinessName { get; set; }
        [ForeignKey("ConsumerGuid")]
        public virtual Consumer Consumer { get; set; } = null!;
        [ForeignKey("RelationshipToIndividualId")]
        public virtual ConsumerAgentCodes RelationshipToIndividual { get; set; } = null!;
    }
}
