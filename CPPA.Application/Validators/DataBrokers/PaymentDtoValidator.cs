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
    public class PaymentDtoValidator : BaseValidator<PaymentDto>
    {
        public PaymentDtoValidator()
        {
            RuleFor(x => x.DatabrokerId)
                .NotEmpty().WithMessage("Data Broker ID is required.");

            RuleFor(x => x.Amount)
                .GreaterThan(0).When(x => x.Amount.HasValue).WithMessage("Amount must be greater than zero if provided.");
            // .NotEmpty().WithMessage("Amount is required."); // If always required

            RuleFor(x => x.PaymentDate)
                .NotEmpty().WithMessage("Payment Date is required.");

            RuleFor(x => x.PaymentStatusId)
                .NotEmpty().WithMessage("Payment Status ID is required.");

            RuleFor(x => x.FinancialYearId)
                .NotEmpty().WithMessage("Financial Year ID is required.");

            RuleFor(x => x.PaymentTypeId)
                .NotEmpty().WithMessage("Payment Type ID is required.");
        }
    }
}
