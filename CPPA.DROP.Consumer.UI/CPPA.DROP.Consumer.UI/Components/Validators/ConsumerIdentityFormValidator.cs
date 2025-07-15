using FluentValidation;
using CPPA.SharedKernel.DTOs.Consumers;

namespace CPPA.DROP.Consumer.UI.Components.Validators
{
    public class ConsumerIdentityFormValidator : AbstractValidator<ConsumerIdentityFormDto>
    {
        public ConsumerIdentityFormValidator()
        {

            RuleForEach(idG => idG.Names).SetValidator(new ConsumerNameValidator());

            RuleFor(idG => idG.DateOfBirth).SetValidator(new ConsumerDateOfBirthValidator());

            RuleForEach(idG => idG.ZipCodes).SetValidator(new ConsumerZipCodeValidator());

            RuleForEach(idG => idG.EmailAddresses).SetValidator(new ConsumerEmailAddressValidatorWithVerification());

            RuleForEach(idG => idG.PhoneNumbers).SetValidator(new ConsumerPhoneNumberValidatorWithVerification());

            // Collection validation
            RuleFor(idG => idG.Names)
                .Must(names => names.Where(name => !name.ToDelete()).ToList().Count > 0)
                .WithMessage("At least one name is required.");

            RuleFor(idG => idG.DateOfBirth)
                .NotNull()
                .WithMessage("Date of Birth is required");
        }
    }

    public class ConsumerNameValidator : AbstractValidator<ConsumerNameDto>
    {
        public ConsumerNameValidator()
        {

            RuleFor(Name => Name.LastName)
            .NotNull()
            .NotEmpty()
            .WithMessage("Last Name is required.");

            RuleFor(Name => Name.LastName)
            .Matches(@"^[a-zA-Z\s'-]+$")
            .When(Name => !string.IsNullOrEmpty(Name.LastName))
            .When(Name => !Name.IsSaved())
            .WithMessage("Last Name can only contain letters, spaces, hyphens, and apostrophes.");

            RuleFor(Name => Name.FirstName)
            .NotNull()
            .NotEmpty()
            .WithMessage("First Name is required.");

            RuleFor(Name => Name.FirstName)
            .Matches(@"^[a-zA-Z\s'-]+$")
            .When(Name => !string.IsNullOrEmpty(Name.FirstName))
            .When(Name => !Name.IsSaved())
            .WithMessage("First Name can only contain letters, spaces, hyphens, and apostrophes.");

            RuleFor(Name => Name.MiddleName)
           .Matches(@"^[a-zA-Z\s'-]+$")
            .When(Name => !string.IsNullOrEmpty(Name.MiddleName))
            .When(Name => !Name.IsSaved())
           .WithMessage("Middle Name can only contain letters, spaces, hyphens, and apostrophes.");

            RuleFor(Name => Name.Suffix)
               .Matches(@"^[a-zA-Z]+$")
               .When(Name => !string.IsNullOrEmpty(Name.Suffix))
               .When(Name => !Name.IsSaved())
               .WithMessage("Suffix can only contain letters.");
        }
    }
    public class ConsumerDateOfBirthValidator : AbstractValidator<string>
    {
        public ConsumerDateOfBirthValidator()
        {
            RuleFor(dobStr => dobStr)
                .NotEmpty()
                .WithMessage("Date of Birth is required.")
                .Must(dobStr => DateTime.TryParse(dobStr, out var date) && date < DateTime.Now)
                .WithMessage("Date must be a valid date in the past.");
        }
    }

    public class ConsumerZipCodeValidator : AbstractValidator<ConsumerZipCodeDto>
    {
        public ConsumerZipCodeValidator()
        {
            RuleFor(ZipCode => ZipCode.ZipCode)
                .Matches(@"^\d{5}$")
                .When(ZipCode => !string.IsNullOrEmpty(ZipCode.ZipCode))
                .When(ZipCode => !ZipCode.IsSaved())
                .WithMessage("'Zip Code' must be a valid 5-digit zip code");

        }
    }


    public class ConsumerPhoneNumberValidator : AbstractValidator<ConsumerPhoneDto>
    {
        public ConsumerPhoneNumberValidator()
        {

            ClassLevelCascadeMode = CascadeMode.Stop;

            RuleFor(PhoneNumber => PhoneNumber.PhoneNumber)
                .Must((PhoneNumber, Value) => !PhoneNumber.isDuplicate)
                .When(PhoneNumber => !string.IsNullOrEmpty(PhoneNumber.PhoneNumber))
                .WithMessage("Duplicate phone numbers are not allowed.")
                .When(PhoneNumber => !PhoneNumber.IsSaved());

            RuleFor(PhoneNumber => PhoneNumber.PhoneNumber).NotNull()
                .NotEmpty()
                .WithMessage("\'Phone Number\' must not be empty.");

            RuleFor(PhoneNumber => PhoneNumber.PhoneNumber)
            .Matches(@"^\+1\d{10}$")
            .WithMessage("Enter the Phone Number with the Country Code ")
            .When(PhoneNumber => !string.IsNullOrEmpty(PhoneNumber.PhoneNumber))
            .When(PhoneNumber => !PhoneNumber.IsSaved());

        }
    }

    public class ConsumerPhoneNumberValidatorWithVerification : ConsumerPhoneNumberValidator
    {
        public ConsumerPhoneNumberValidatorWithVerification()
        {
            RuleFor(PhoneNumber => PhoneNumber.PhoneNumber)
                .Must((PhoneNumber, Value) => PhoneNumber.IsVerifiedStatus == VerificationStatus.VERIFIED)
                .When(PhoneNumber => !string.IsNullOrEmpty(PhoneNumber.PhoneNumber))
                .WithMessage("Phone number must be verified.")
                .When(PhoneNumber => !PhoneNumber.IsSaved());
        }
    }

    public class ConsumerEmailAddressValidator : AbstractValidator<ConsumerEmailDto>
    {
        public ConsumerEmailAddressValidator()
        {

            ClassLevelCascadeMode = CascadeMode.Stop;

            RuleFor(EmailAddress => EmailAddress.Email)
                .Must((EmailAddress, Value) => !EmailAddress.isDuplicate)
                .When(EmailAddress => !string.IsNullOrEmpty(EmailAddress.Email))
                .WithMessage("Duplicate email addresses are not allowed.")
                .When(EmailAddress => !EmailAddress.IsSaved());

            RuleFor(EmailAddress => EmailAddress.Email)
                .Matches(@"^[^@\s]+@[^@\s]+\.[^@\s]+$") // Basic email validation regex
                .When(EmailAddress => !string.IsNullOrEmpty(EmailAddress.Email))
                .WithMessage("\'Email Address\' must be a valid email.")
                .When(EmailAddress => !EmailAddress.IsSaved());

        }
    }

    public class ConsumerEmailAddressValidatorWithVerification : ConsumerEmailAddressValidator
    {

        public ConsumerEmailAddressValidatorWithVerification()
        {
            RuleFor(EmailAddress => EmailAddress.Email)
                .Must((EmailAddress, Value) => EmailAddress.IsVerifiedStatus == VerificationStatus.VERIFIED)
                .When(EmailAddress => !string.IsNullOrEmpty(EmailAddress.Email))
                .When(EmailAddress => !EmailAddress.IsSaved())
                .WithMessage("Email address must be verified.");
        }
    }
}