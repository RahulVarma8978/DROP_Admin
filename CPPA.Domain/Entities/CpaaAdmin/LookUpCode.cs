using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CPPA.Domain.Entities.Base;
using CPPA.Domain.Entities.Consumer;

namespace CPPA.Domain.Entities.CpaaAdmin
{
    public class LookUpCode : EntityBase
    {
        [Key]
        public Guid Id { get; set; }

        public Guid StatusTypeId { get; set; }

        [StringLength(100)]
        public string CodeName { get; set; } = null!;

        [StringLength(255)]
        public string? Description { get; set; }

        public int Order { get; set; }

        public bool IsActive { get; set; }        

        public byte[] RowVersion { get; set; } = null!;

        public virtual ICollection<CommunicationTemplate> CommunicationTemplates { get; set; } = new List<CommunicationTemplate>();

       

        //public virtual ICollection<ConsumerDevice> ConsumerDevices { get; set; } = new List<ConsumerDevice>();

        //public virtual ICollection<ConsumerName> ConsumerNames { get; set; } = new List<ConsumerName>();


        public virtual ICollection<DataBrokerKey> DataBrokerKeys { get; set; } = new List<DataBrokerKey>();

        public virtual ICollection<DataBrokerQuestionAnswer> DataBrokerQuestionAnswers { get; set; } = new List<DataBrokerQuestionAnswer>();

        public virtual ICollection<DataBroker> DataBrokers { get; set; } = new List<DataBroker>();

        //public virtual ICollection<DropRequest> DropRequests { get; set; } = new List<DropRequest>();


        //public virtual ICollection<DatabrokerPayment> DatabrokerPayments { get; set; } = new List<DatabrokerPayment>();

        [ForeignKey("StatusTypeId")]
        public virtual LookUpType StatusType { get; set; } = null!;


    }
}
