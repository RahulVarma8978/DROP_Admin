using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CPPA.SharedKernel.DTOs.DataBrokers
{
    public class DataBrokerQuestionDto
    {
        public Guid Id { get; set; }
        public Guid FinancialYearId { get; set; }
        public string QuestionText { get; set; }
        public Guid QuestionTypeId { get; set; }
        public bool HasParentQuestion { get; set; }
        public bool IsRequired { get; set; }
        public Guid? ParentQuestionId { get; set; }
        public string? Condition { get; set; }
        public string? ConditionValue { get; set; }
        public int PageNumber { get; set; }
        public int? Orderby { get; set; }

        public virtual LookUpCodeDto QuestionType { get; set; } = null!;

        public virtual FinancialYearDto FinancialYear { get; set; } = null!;

        //public virtual DataBrokerQuestionDto ParentQuestion { get; set; } = null!;

        public virtual List<DataBrokerQuestionDto> ChildQuestions { get; set; } = new List<DataBrokerQuestionDto>();



        //Added these for creating dynamic questions on Annual Registration wizard
        public string PropertyName { get; set; }
        public string ParentPropertyName { get; set; }
        public string ExpectedParentValue { get; set; }
        public object PropertyValue { get; set; }
    }
}
