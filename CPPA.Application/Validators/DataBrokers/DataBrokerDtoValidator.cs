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
    public class DataBrokerDtoValidator : BaseValidator<DataBrokerDto>
    {
        public DataBrokerDtoValidator()
        {
            RuleFor(x => x.OrganizationName)
                .NotEmpty().WithMessage("Organization Name is required.")
                .MaximumLength(500).WithMessage("Organization Name cannot exceed 500 characters.");

            RuleFor(x => x.BusinessName)
                .MaximumLength(500).WithMessage("Business Name cannot exceed 500 characters.");

            RuleFor(x => x.PrimaryWebSite)
                .NotEmpty().WithMessage("Primary Website is required.")
                .MaximumLength(300).WithMessage("Primary Website cannot exceed 300 characters.")
                .Must(uri => Uri.TryCreate(uri, UriKind.Absolute, out _))
                .When(x => !string.IsNullOrEmpty(x.PrimaryWebSite))
                .WithMessage("Primary Website must be a valid URL.");

            // Address is nvarchar(max), so no length check here unless a business rule dictates it
            RuleFor(x => x.Address).MaximumLength(4000); // Example if there's a soft limit

            RuleFor(x => x.PrimaryEmailAddress)
                .NotEmpty().WithMessage("Primary Email Address is required.")
                .EmailAddress().WithMessage("Invalid Primary Email Address format.")
                .MaximumLength(200).WithMessage("Primary Email Address cannot exceed 200 characters.");

            RuleFor(x => x.PrimaryPhoneNumber)
                .MaximumLength(50).WithMessage("Primary Phone Number cannot exceed 50 characters.")
                .Matches(@"^\+?[0-9\s\-\(\)]*$").When(x => !string.IsNullOrEmpty(x.PrimaryPhoneNumber))
                .WithMessage("Invalid Primary Phone Number format.");

            //RuleFor(x => x.PrimaryAddressComments)
            //    .NotEmpty().WithMessage("Primary Address Comments are required.");
            // nvarchar(max), no length check unless business rule

            RuleFor(x => x.PointOfContactLastName)
                .NotEmpty().WithMessage("Point of Contact Last Name is required.")
                .MaximumLength(100).WithMessage("Point of Contact Last Name cannot exceed 100 characters.");

            RuleFor(x => x.PointOfContactFirstName)
                .NotEmpty().WithMessage("Point of Contact First Name is required.")
                .MaximumLength(100).WithMessage("Point of Contact First Name cannot exceed 100 characters.");

            RuleFor(x => x.PointOfContactMiddleName) // Typo from schema
                .MaximumLength(100).WithMessage("Point of Contact Middle Name cannot exceed 100 characters.");

            RuleFor(x => x.PointOfContactEmailAddress)
                .NotEmpty().WithMessage("Point of Contact Email Address is required.")
                .EmailAddress().WithMessage("Invalid Point of Contact Email Address format.")
                .MaximumLength(100).WithMessage("Point of Contact Email Address cannot exceed 100 characters.");

            RuleFor(x => x.PointOfContactPhoneNumber)
                .NotEmpty().WithMessage("Point of Contact Phone Number is required.")
                .MaximumLength(20).WithMessage("Point of Contact Phone Number cannot exceed 20 characters.")
                .Matches(@"^\+?[0-9\s\-\(\)]*$").WithMessage("Invalid Point of Contact Phone Number format.");

            //RuleFor(x => x.FinancialYearId)
            //    .NotEmpty().WithMessage("Financial Year ID is required.");

            //RuleFor(x => x.StatusCodeId)
            //    .NotEmpty().WithMessage("Status Code ID is required.");

            RuleFor(x => x.AddressFields).NotEmpty().WithMessage("Data Broker address details are required.")
                .SetValidator(new DataBrokerAddressDtoValidator());
        }
    }

    public class DataBrokerCreateDtoValidator : BaseValidator<DataBrokerCreateDto>
    {
        public DataBrokerCreateDtoValidator()
        {
            RuleFor(x => x.OrganizationName)
                .NotEmpty().WithMessage("Organization Name is required.")
                .MaximumLength(500).WithMessage("Organization Name cannot exceed 500 characters.");

            RuleFor(x => x.BusinessName)
                .MaximumLength(500).WithMessage("Business Name cannot exceed 500 characters.");

            RuleFor(x => x.PrimaryWebSite)
                .NotEmpty().WithMessage("Primary Website is required.")
                .MaximumLength(300).WithMessage("Primary Website cannot exceed 300 characters.")
                .Must(uri => Uri.TryCreate(uri, UriKind.Absolute, out _))
                .When(x => !string.IsNullOrEmpty(x.PrimaryWebSite))
                .WithMessage("Primary Website must be a valid URL.");

            // Address is nvarchar(max), so no length check here unless a business rule dictates it
            RuleFor(x => x.Address).MaximumLength(4000); // Example if there's a soft limit

            RuleFor(x => x.PrimaryEmailAddress)
                .NotEmpty().WithMessage("Primary Email Address is required.")
                .EmailAddress().WithMessage("Invalid Primary Email Address format.")
                .MaximumLength(200).WithMessage("Primary Email Address cannot exceed 200 characters.");

            RuleFor(x => x.PrimaryPhoneNumber)
                .MaximumLength(50).WithMessage("Primary Phone Number cannot exceed 50 characters.")
                .Matches(@"^\+?[0-9\s\-\(\)]*$").When(x => !string.IsNullOrEmpty(x.PrimaryPhoneNumber))
                .WithMessage("Invalid Primary Phone Number format.");

            //RuleFor(x => x.PrimaryAddressComments)
            //    .NotEmpty().WithMessage("Primary Address Comments are required.");
            // nvarchar(max), no length check unless business rule

            RuleFor(x => x.PointOfContactLastName)
                .NotEmpty().WithMessage("Point of Contact Last Name is required.")
                .MaximumLength(100).WithMessage("Point of Contact Last Name cannot exceed 100 characters.");

            RuleFor(x => x.PointOfContactFirstName)
                .NotEmpty().WithMessage("Point of Contact First Name is required.")
                .MaximumLength(100).WithMessage("Point of Contact First Name cannot exceed 100 characters.");

            RuleFor(x => x.PointOfContactMiddleName) // Typo from schema
                .MaximumLength(100).WithMessage("Point of Contact Middle Name cannot exceed 100 characters.");

            RuleFor(x => x.PointOfContactEmailAddress)
                .NotEmpty().WithMessage("Point of Contact Email Address is required.")
                .EmailAddress().WithMessage("Invalid Point of Contact Email Address format.")
                .MaximumLength(100).WithMessage("Point of Contact Email Address cannot exceed 100 characters.");

            RuleFor(x => x.PointOfContactPhoneNumber)
                .NotEmpty().WithMessage("Point of Contact Phone Number is required.")
                .MaximumLength(20).WithMessage("Point of Contact Phone Number cannot exceed 20 characters.")
                .Matches(@"^\+?[0-9\s\-\(\)]*$").WithMessage("Invalid Point of Contact Phone Number format.");

            //RuleFor(x => x.FinancialYearId)
            //    .NotEmpty().WithMessage("Financial Year ID is required.");

            //RuleFor(x => x.StatusCodeId)
            //    .NotEmpty().WithMessage("Status Code ID is required.");

            RuleFor(x => x.AddressFields).NotEmpty().WithMessage("Data Broker address details are required.")
                .SetValidator(new DataBrokerAddressDtoValidator());
        }
    }
}
