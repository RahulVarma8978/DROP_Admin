using FluentValidation;
using CPPA.DROP.Consumers.ViewModel;

namespace CPPA.DROP.Consumers.Components.Validators
{
    public class IDGraphFormValidator : AbstractValidator<IDGraphForm>
    {

        public IDGraphFormValidator()
        {


            RuleForEach(idG => idG.Names).SetValidator(new NameValidator());

            RuleForEach(idG => idG.DateOfBirths).SetValidator(new DateOfBirthValidator());

            RuleForEach(idG => idG.ZipCodes).SetValidator(new ZipCodeValidator());

            //RuleForEach(idG => idG.EmailAddresses).SetValidator(new EmailAddressValidatorWithVerification());

            //RuleForEach(idG => idG.PhoneNumbers).SetValidator(new PhoneNumberValidatorWithVerification());


            // Collection validation
            RuleFor(idG => idG.Names)
                .Must(names => names.Where(name => !name.ToDelete).ToList().Count > 0)
                .WithMessage("At least one name is required.");

            RuleFor(idG => idG.DateOfBirths)
                .Must(dates => dates.Where(date => !date.ToDelete).ToList().Count > 0)
                .WithMessage("At least one Date of Birth is required");

            RuleFor(idG => idG.DateOfBirths)
                .Must(dates => dates.Where(date => !date.ToDelete).ToList().Count < 2)
                .WithMessage("Only one Date Of Birth can be added");

        }
    }

    public class NameValidator : AbstractValidator<IDGName>
    {

        public NameValidator()
        {

            RuleFor(Name => Name.LastName)
            .NotNull()
            .NotEmpty()
            .WithMessage("Last Name is required.");

            RuleFor(Name => Name.LastName)
            .Matches(@"^[a-zA-Z\s'-]+$")
            .When(Name => !string.IsNullOrEmpty(Name.LastName))
            .When(Name => !Name.isSaved)
            .WithMessage("Last Name can only contain letters, spaces, hyphens, and apostrophes.");

            RuleFor(Name => Name.FirstName)
            .NotNull()
            .NotEmpty()
            .WithMessage("First Name is required.");

            RuleFor(Name => Name.FirstName)
            .Matches(@"^[a-zA-Z\s'-]+$")
            .When(Name => !string.IsNullOrEmpty(Name.FirstName))
            .When(Name => !Name.isSaved)
            .WithMessage("First Name can only contain letters, spaces, hyphens, and apostrophes.");

            RuleFor(Name => Name.MiddleName)
           .Matches(@"^[a-zA-Z\s'-]+$")
            .When(Name => !string.IsNullOrEmpty(Name.MiddleName))
            .When(Name => !Name.isSaved)
           .WithMessage("Middle Name can only contain letters, spaces, hyphens, and apostrophes.");

            RuleFor(Name => Name.Suffix)
               .Matches(@"^[a-zA-Z]+$")
               .When(Name => !string.IsNullOrEmpty(Name.Suffix))
               .When(Name => !Name.isSaved)
               .WithMessage("Suffix can only contain letters.");
        }
    }

    public class DateOfBirthValidator : AbstractValidator<IDGDate>
    {

        public DateOfBirthValidator()
        {

            RuleFor(Dob => Dob.Date)
                .Must(Date => Date < DateOnly.FromDateTime(DateTime.Now.AddYears(-5)))
                .When(Dob => !Dob.isSaved)
                .WithMessage("Date of Birth must be more than 5 years in the past.");

        }
    }


    public class ZipCodeValidator : AbstractValidator<IDGZipCode>
    {
        public ZipCodeValidator()
        {
            RuleFor(ZipCode => ZipCode.Value)
                .Matches(@"^\d{5}$")
                .When(ZipCode => !string.IsNullOrEmpty(ZipCode.Value))
                .When(ZipCode => !ZipCode.isSaved)
                .WithMessage("'Zip Code' must be a valid 5-digit zip code");

        }
    }


    public class PhoneNumberValidator : AbstractValidator<IDGPhone>
    {
        public PhoneNumberValidator()
        {

            ClassLevelCascadeMode = CascadeMode.Stop;

            RuleFor(PhoneNumber => PhoneNumber.Value)
                .Must((PhoneNumber, Value) => !PhoneNumber.isDuplicate)
                .When(PhoneNumber => !string.IsNullOrEmpty(PhoneNumber.Value))
                .WithMessage("Duplicate phone numbers are not allowed.")
                .When(PhoneNumber => !PhoneNumber.isSaved);

            //RuleFor(PhoneNumber => PhoneNumber.Value).NotNull()
            //    .NotEmpty()
            //    .WithMessage("\'Phone Number\' must not be empty.");

            RuleFor(PhoneNumber => PhoneNumber.Value)
            .Matches(@"^\d{10}$")
            .WithMessage("'Phone Number' must be a valid 10-digit number.")
            .When(PhoneNumber => !string.IsNullOrEmpty(PhoneNumber.Value))
            .When(PhoneNumber => !PhoneNumber.isSaved);

        }
    }

    public class PhoneNumberValidatorWithVerification : PhoneNumberValidator
    {
        public PhoneNumberValidatorWithVerification()
        {
            RuleFor(PhoneNumber => PhoneNumber.Value)
                .Must((PhoneNumber, Value) => PhoneNumber.isVerified == VerificationStatus.VERIFIED)
                .When(PhoneNumber => !string.IsNullOrEmpty(PhoneNumber.Value))
                .WithMessage("Phone number must be verified.")
                .When(PhoneNumber => !PhoneNumber.isSaved);
        }
    }

    public class EmailAddressValidator : AbstractValidator<IDGEmail>
    {
        public EmailAddressValidator()
        {

            ClassLevelCascadeMode = CascadeMode.Stop;

            RuleFor(EmailAddress => EmailAddress.Value)
                .Must((EmailAddress, Value) => !EmailAddress.isDuplicate)
                .When(EmailAddress => !string.IsNullOrEmpty(EmailAddress.Value))
                .WithMessage("Duplicate email addresses are not allowed.")
                .When(EmailAddress => !EmailAddress.isSaved);

            RuleFor(EmailAddress => EmailAddress.Value)
                .Matches(@"^[^@\s]+@[^@\s]+\.[^@\s]+$") // Basic email validation regex
                .When(EmailAddress => !string.IsNullOrEmpty(EmailAddress.Value))
                .WithMessage("\'Email Address\' must be a valid email.")
                .When(EmailAddress => !EmailAddress.isSaved);

        }
    }

    public class EmailAddressValidatorWithVerification : EmailAddressValidator
    {

        public EmailAddressValidatorWithVerification()
        {
            RuleFor(EmailAddress => EmailAddress.Value)
                .Must((EmailAddress, Value) => EmailAddress.isVerified == VerificationStatus.VERIFIED)
                .When(EmailAddress => !string.IsNullOrEmpty(EmailAddress.Value))
                .When(EmailAddress => !EmailAddress.isSaved)
                .WithMessage("Email address must be verified.");
        }
    }
}