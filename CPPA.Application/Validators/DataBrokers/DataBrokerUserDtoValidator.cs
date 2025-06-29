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
    public class DataBrokerUserDtoValidator : BaseValidator<DataBrokerUserDto>
    {
        //public DataBrokerUserDtoValidator()
        //{
        //    //RuleFor(x => x.DatabrokerId)
        //    //    .NotEmpty().WithMessage("Data Broker ID is required.");

        //    RuleFor(x => x.OrganizationEinTin)
        //        .NotEmpty().WithMessage("Organization EIN/TIN is required.")
        //        .Matches(@"^\d{9}$").WithMessage("Organization EIN/TIN is a 9-digit number.")
        //        .MaximumLength(9).WithMessage("Organization EIN/TIN cannot exceed 9 characters.");

        //    RuleFor(x => x.LoginEmail)
        //        .NotEmpty().WithMessage("Login Email is required.")
        //        .EmailAddress().WithMessage("Invalid Login Email format.")
        //        .MaximumLength(100).WithMessage("Login Email cannot exceed 100 characters.");

        //    RuleFor(x => x.Databroker).NotEmpty().WithMessage("Data Broker details are required.")
        //        .SetValidator(new DataBrokerDtoValidator());
        //}
    }
}
