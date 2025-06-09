using CPPA.SharedKernel.DTOs.Consumers;
using FluentValidation;

namespace CPPA.Application.Validators.Consumers
{
    public class ConsumerEmailDtoValidator : AbstractValidator<ConsumerEmailDto>
    {
        public ConsumerEmailDtoValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("Invalid email format.");
        }
    }
}
