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
    public class DataBrokerQuestionAnswerDtoValidator : BaseValidator<DataBrokerQuestionAnswerDto>
    {
        public DataBrokerQuestionAnswerDtoValidator()
        {
            RuleFor(x => x.DataBrokerId)
                .NotEmpty().WithMessage("Data Broker ID is required.");

            RuleFor(x => x.QuestionId)
                .NotEmpty().WithMessage("Question ID is required.");

            RuleFor(x => x.QuestionAnswers)
                //.NotEmpty().WithMessage("Question Answer is required.")
                .MaximumLength(500).WithMessage("Question Answer cannot exceed 500 characters.");

            RuleFor(x => x.StatusCodeId)
                .NotEmpty().WithMessage("Status Code ID is required.");

            // Comments is NVARCHAR(MAX), no length validation unless business rule
            // RuleFor(x => x.Comments).NotEmpty().When(x => ... some condition ...); // If conditionally required
        }
    }
}
