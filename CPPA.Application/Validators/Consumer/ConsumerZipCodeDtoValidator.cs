using CPPA.SharedKernel.DTOs.Consumers;
using FluentValidation;

namespace CPPA.Application.Validators.Consumers
{
    public class ConsumerZipCodeDtoValidator : AbstractValidator<ConsumerZipCodeDto>
    {
        public ConsumerZipCodeDtoValidator()
        {
            RuleFor(x => x.ZipCode)
                .NotEmpty()
                .Matches(@"^\d{5}(-\d{4})?$").WithMessage("Invalid zip code format.");
        }
    }
}
