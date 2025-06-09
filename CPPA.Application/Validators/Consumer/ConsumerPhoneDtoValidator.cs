using CPPA.SharedKernel.DTOs.Consumers;
using FluentValidation;

namespace CPPA.Application.Validators.Consumers
{
    public class ConsumerPhoneDtoValidator : AbstractValidator<ConsumerPhoneDto>
    {
        public ConsumerPhoneDtoValidator()
        {
            RuleFor(x => x.PhoneNumber)
                .NotEmpty()
                .Matches(@"^\+?\d{10,15}$").WithMessage("Phone number must be valid.");
        }
    }
}
