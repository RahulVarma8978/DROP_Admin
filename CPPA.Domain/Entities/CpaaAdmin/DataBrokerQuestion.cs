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
    public class DataBrokerQuestion : EntityBase
    {
        [Key]
        public Guid Id { get; set; }

        public int QuestionsYear { get; set; }

        public string QuestionText { get; set; } = null!;

        public string QuestionType { get; set; } = null!;

        public bool HasParentQuestion { get; set; }

        public bool IsRequired { get; set; }

        public int? ParentQuestionId { get; set; }

        [StringLength(500)]
        public string? Condition { get; set; }

        [StringLength(500)]
        public string? ConditionValue { get; set; }

        public int PageNumber { get; set; }

        public int? Orderby { get; set; }        

        public byte[] RowVersion { get; set; } = null!;

        [InverseProperty("Question")]
        public virtual ICollection<DataBrokerQuestionAnswer> DataBrokerQuestionAnswers { get; set; } = new List<DataBrokerQuestionAnswer>();
    }
}
