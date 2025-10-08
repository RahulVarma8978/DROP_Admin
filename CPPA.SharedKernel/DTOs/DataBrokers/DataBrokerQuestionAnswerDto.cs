using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CPPA.SharedKernel.DTOs.DataBrokers
{
    public class DataBrokerQuestionAnswerDto
    {
        public Guid Id { get; set; }
        public Guid DataBrokerId { get; set; }
        public Guid QuestionId { get; set; }
        public string QuestionAnswers { get; set; }
        public Guid StatusCodeId { get; set; }
        public string? Comments { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }

        public byte[]? RowVersion { get; set; }

        //public virtual FinancialYearDto FinancialYear { get; set; }

        //public virtual LookUpCodeDto StatusCode { get; set; } = null!;

        //public virtual DataBrokerQuestionDto Question { get; set; }
    }
}
