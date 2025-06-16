using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CPPA.SharedKernel.DTOs.DataBrokers
{
    public class DataBrokerQuestionDto
    {
        public Guid Id { get; set; }
        public int QuestionsYear { get; set; }
        public string QuestionText { get; set; }
        public string QuestionType { get; set; }
        public bool HasParentQuestion { get; set; }
        public bool IsRequired { get; set; }
        public int? ParentQuestionId { get; set; }
        public string? Condition { get; set; }
        public string? ConditionValue { get; set; }
        public int PageNumber { get; set; }
        public int? Orderby { get; set; }
    }
}
