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

        public Guid FinancialYearId { get; set; }

        public string QuestionText { get; set; } = null!;

        public Guid QuestionTypeId { get; set; }

        public bool HasParentQuestion { get; set; }

        public bool IsRequired { get; set; }

        public Guid? ParentQuestionId { get; set; }

        [StringLength(500)]
        public string? Condition { get; set; }

        [StringLength(500)]
        public string? ConditionValue { get; set; }

        public int PageNumber { get; set; }

        public int? Orderby { get; set; }        

        public byte[] RowVersion { get; set; } = null!;

        [InverseProperty("Question")]
        public virtual ICollection<DataBrokerQuestionAnswer> DataBrokerQuestionAnswers { get; set; } = new List<DataBrokerQuestionAnswer>();

        [ForeignKey("QuestionTypeId")]
        public virtual LookUpCode QuestionType { get; set; }

        [ForeignKey("FinancialYearId")]
        public virtual FinancialYear FinancialYear { get; set; } = null!;

        [ForeignKey("ParentQuestionId")]
        [InverseProperty("ChildQuestions")]
        public virtual DataBrokerQuestion ParentQuestion { get; set; } = null!;


        [InverseProperty("ParentQuestion")]
        public virtual ICollection<DataBrokerQuestion> ChildQuestions { get; set; } = new List<DataBrokerQuestion>();
    }

    public class DataBrokerQuestionTypeIds
    {
        public static readonly Guid Checkbox = new Guid("10ab5f4f-85c4-4c95-bbbc-f249d446dcb6");
        public static readonly Guid Date = new Guid("8babf7d6-482c-4b6e-8387-d54a1f048415");
        public static readonly Guid Hyperlink = new Guid("7c0f9113-0d8e-48e6-a5b1-6cfd9d2c1d06");
        public static readonly Guid Label = new Guid("4331ecef-3bc2-4979-a1a3-c9d2e7c2bf02");
        public static readonly Guid Number = new Guid("cc656f94-5832-4ec8-bba5-dc642721a62d");
        public static readonly Guid Textarea = new Guid("452d8697-4e15-47e8-a1b1-a838cffd0b0e");
        public static readonly Guid Textbox = new Guid("1b7bea06-dd3b-4683-8415-652533bd6596");
        public static readonly Guid RadioButton = new Guid("1B7BEA06-DD3B-4683-8415-652533BD6599");
    }
}
