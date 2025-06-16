using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CPPA.Application.Common.Validators;
using CPPA.SharedKernel.DTOs.DataBrokers;
using FluentValidation;

namespace CPPA.Application.Validators.DataBrokers
{
    public class DataBrokerQuestionDtoValidator : BaseValidator<DataBrokerQuestionDto>
    {
        public DataBrokerQuestionDtoValidator()
        {
            RuleFor(x => x.QuestionsYear)
                .NotEmpty().WithMessage("Questions Year is required.")
                .Equal(DateTime.Now.Year).WithMessage($"Questions Year must be current year {DateTime.Now.Year}.");


            RuleFor(x => x.QuestionText)
                .NotEmpty().WithMessage("Question Text is required.");
            // NVARCHAR(MAX) - no length validation unless business rule

            RuleFor(x => x.QuestionType)
                .NotEmpty().WithMessage("Question Type is required.");
            // NVARCHAR(MAX) - no length validation unless business rule

            RuleFor(x => x.ParentQuestionId)
                .NotNull()
                .When(x => x.HasParentQuestion)
                .WithMessage("Parent Question ID is required when 'Has Parent Question' is true.");

            RuleFor(x => x.Condition)
                .MaximumLength(500).WithMessage("Condition cannot exceed 500 characters.");

            RuleFor(x => x.ConditionValue)
                .MaximumLength(500).WithMessage("Condition Value cannot exceed 500 characters.");

            RuleFor(x => x.PageNumber)
                .NotEmpty().WithMessage("Page Number is required.")
                .GreaterThan(0).WithMessage("Page Number must be a positive integer.");

            RuleFor(x => x.Orderby)
                .GreaterThanOrEqualTo(0).When(x => x.Orderby.HasValue)
                .WithMessage("Order By must be a non-negative integer if provided.");
        }
    }
}
