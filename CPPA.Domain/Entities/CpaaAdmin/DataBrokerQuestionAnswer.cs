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
        public string QuestionAnwers { get; set; } = null!;

        public Guid StatusCodeId { get; set; }

        public Guid FinancialYearId { get; set; }

        public string Comments { get; set; } = null!;       

        public byte[] RowVersion { get; set; } = null!;

        [ForeignKey("DataBrokerId")]
        [InverseProperty("DataBrokerQuestionAnswers")]
        public virtual DataBroker DataBroker { get; set; } = null!;

        [ForeignKey("QuestionId")]
        [InverseProperty("DataBrokerQuestionAnswers")]
        public virtual DataBrokerQuestion Question { get; set; } = null!;

        [ForeignKey("StatusCodeId")]
        [InverseProperty("DataBrokerQuestionAnswers")]
        public virtual LookUpCode StatusCode { get; set; } = null!;

        [ForeignKey("FinancialYearId")]
        public virtual FinancialYear FinancialYear { get; set; } = null!;
    }
}
