using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CPPA.SharedKernel.DTOs.DataBrokers;
using FluentValidation;

namespace CPPA.Application.Validators.DataBrokers
{
    public class DataBrokerAddressDtoValidator : AbstractValidator<DataBrokerAddressDto>
    {
        public DataBrokerAddressDtoValidator()
        {
            RuleFor(x => x.Street)
                .NotEmpty().WithMessage("Street Address is required.")
                .MaximumLength(200).WithMessage("Street Address cannot exceed 200 characters.");

            RuleFor(x => x.State)
                .NotEmpty().WithMessage("State is required.")
                .MaximumLength(20).WithMessage("State cannot exceed 20 characters.");

            RuleFor(x => x.City)
                .NotEmpty().WithMessage("City is required.")
                .MaximumLength(50).WithMessage("City cannot exceed 50 characters.");

            RuleFor(x => x.ZipCode)
                .NotEmpty().WithMessage("ZipCode is required.")
                .MaximumLength(10).WithMessage("ZipCode cannot exceed 10 characters.");

            RuleFor(x => x.Country)
                .NotEmpty().WithMessage("Country is required.")
                .MaximumLength(100).WithMessage("Country cannot exceed 100 characters.");
        }
    }
}
