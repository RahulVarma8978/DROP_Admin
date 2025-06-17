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
    public class DataBrokerKeyDtoValidator : BaseValidator<DataBrokerKeyDto>
    {
        //public DataBrokerKeyDtoValidator()
        //{
        //    RuleFor(x => x.DatabrokerId)
        //        .NotEmpty().WithMessage("Data Broker ID is required.");

        //    RuleFor(x => x.BrokerKey)
        //        .MaximumLength(100).WithMessage("Broker Key cannot exceed 100 characters.");

        //    RuleFor(x => x.StartDate)
        //        .NotEmpty().WithMessage("Start Date is required.");

        //    RuleFor(x => x.EndDate)
        //        .NotEmpty().WithMessage("End Date is required.")
        //        .GreaterThan(x => x.StartDate).WithMessage("End Date must be after Start Date.");

        //    RuleFor(x => x.StatusCodeId)
        //        .NotEmpty().WithMessage("Status Code ID is required.");
        //}
    }
}
