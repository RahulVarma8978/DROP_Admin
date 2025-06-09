using CPPA.Application.Validators.Consumers;
using CPPA.SharedKernel.DTOs.Consumers;
using FluentValidation;

public class ConsumerCreateDtoValidator : AbstractValidator<ConsumerCreateDto>
{
    public ConsumerCreateDtoValidator()
    {
        RuleFor(x => x.DateOfBirth)
            .NotEmpty()
            .LessThan(DateTime.UtcNow).WithMessage("Date of birth must be in the past.");

        RuleFor(x => x.Names)
            .NotEmpty().WithMessage("At least one name is required.");

        RuleForEach(x => x.Names)
            .SetValidator(new ConsumerNameDtoValidator());

        RuleForEach(x => x.Emails)
            .SetValidator(new ConsumerEmailDtoValidator());

        RuleForEach(x => x.Phones)
            .SetValidator(new ConsumerPhoneDtoValidator());

        RuleForEach(x => x.Devices)
            .SetValidator(new ConsumerDeviceDtoValidator());

        RuleForEach(x => x.ZipCodes)
            .SetValidator(new ConsumerZipCodeDtoValidator());
    }
}
