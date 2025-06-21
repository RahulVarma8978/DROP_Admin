using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CPPA.Domain.Entities.Base;

namespace CPPA.Domain.Entities.CpaaAdmin
{
    public class DataBrokerQuestionAnswer : EntityBase
    {
        [Key]
        public Guid Id { get; set; }

        public Guid DataBrokerId { get; set; }

        public Guid QuestionId { get; set; }

        [StringLength(500)]
        public string QuestionAnswers { get; set; } = null!;

        public Guid StatusCodeId { get; set; }

        public string Comments { get; set; } = null!;       

        public byte[] RowVersion { get; set; } = null!;

        [ForeignKey("DataBrokerId")]
        public virtual DataBroker DataBroker { get; set; } = null!;

        [ForeignKey("QuestionId")]
        [InverseProperty("DataBrokerQuestionAnswers")]
        public virtual DataBrokerQuestion Question { get; set; } = null!;

        [ForeignKey("StatusCodeId")]
        public virtual LookUpCode StatusCode { get; set; } = null!;
    }

    public class DataBrokerQuestionAnswerStatusIds
    {
        public static readonly Guid NotAnswered = new Guid("A72350A4-E9A4-481C-9D7F-0C5673CBBF5C");
        public static readonly Guid Reviewed = new Guid("C96E5C0D-D19B-47D8-A32F-5B1FF742FD5D");
        public static readonly Guid Answered = new Guid("0DA9284F-8140-4445-A2CA-DFDE4A27DC20");
    }
}
